using System.Collections.Concurrent;
using System.Linq;
using CivicConnect.Models.Domain;

namespace CivicConnect.Services;

// Tracks lightweight search telemetry per user and surfaces recommended events
// based on frequently viewed categories and search keywords.
public sealed class EventRecommendationService
{
    private readonly ConcurrentDictionary<string, UserSearchProfile> _profiles =
        new(StringComparer.InvariantCultureIgnoreCase);

    private const int MaxSearchHistory = 25;

    public void RecordSearch(
        string userKey,
        string? searchTerm,
        string? categoryFilter,
        IEnumerable<AdminEvent> visibleEvents,
        IReadOnlyDictionary<Guid, string> categoryLookup)
    {
        if (string.IsNullOrWhiteSpace(userKey))
            return;

        var profile = _profiles.GetOrAdd(userKey, static _ => new UserSearchProfile());

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            profile.AddKeyword(searchTerm);
        }

        if (!string.IsNullOrWhiteSpace(categoryFilter))
        {
            profile.AddCategorySignal(categoryFilter);
        }

        foreach (var adminEvent in visibleEvents)
        {
            if (categoryLookup.TryGetValue(adminEvent.Id, out var category))
            {
                profile.AddCategorySignal(category);
            }
        }
    }

    // Generates personalised event recommendations based on user interaction history.
    // Algorithm:
    // 1. If no upcoming events exist, return empty list immediately
    // 2. If user has no search history, fallback to showing earliest upcoming events (chronological)
    // 3. Rank user's categories by interaction frequency (highest score = strongest interest)
    // 4. Iterate through categories in priority order, matching events from that category
    // 5. Use HashSet to track recommended events and prevent duplicates
    // 6. Stop when we've found enough recommendations (default: 3)
    // 7. If insufficient matches found, backfill with earliest events to reach desired count
    //
    // Performance trade-off:
    // This uses nested loops (O(categories × events)) rather than pre-building indexes.
    // Rationale: Events list is small (typically <50 upcoming events), and this approach
    // allows newly-added events to be immediately discoverable without cache invalidation.
    // The "seen" HashSet provides O(1) duplicate checking whilst keeping memory usage minimal.
    public IReadOnlyList<AdminEvent> GetRecommendations(
        string userKey,
        IReadOnlyList<AdminEvent> upcomingEvents,
        IReadOnlyDictionary<Guid, string> categoryLookup,
        int take = 3)
    {
        if (upcomingEvents.Count == 0)
        {
            return Array.Empty<AdminEvent>();
        }

        // No profile or empty profile: fallback to chronological ordering
        if (!_profiles.TryGetValue(userKey, out var profile) || profile.IsEmpty)
        {
            return upcomingEvents
                .OrderBy(e => e.StartsAt)
                .Take(take)
                .ToList();
        }

        // Rank categories by interaction frequency (highest score = strongest interest signal)
        // Scores accumulate through RecordSearch() calls as users search different categories
        var orderedCategories = profile
            .CategoryScores
            .OrderByDescending(kvp => kvp.Value)
            .Select(kvp => kvp.Key)
            .ToList();

        // Profile exists but has no category data: fallback to chronological
        if (orderedCategories.Count == 0)
        {
            return upcomingEvents
                .OrderBy(e => e.StartsAt)
                .Take(take)
                .ToList();
        }

        var recommended = new List<AdminEvent>(take);
        var seen = new HashSet<Guid>();

        // Iterate through categories in priority order (strongest interests first)
        foreach (var category in orderedCategories)
        {
            // Walk the entire event list for each category to ensure fresh events are discoverable
            // This nested loop is acceptable because upcomingEvents is small (<50 typically)
            // and avoids complex cache invalidation when new events are added
            foreach (var evt in upcomingEvents)
            {
                if (seen.Contains(evt.Id))
                    continue;

                if (!categoryLookup.TryGetValue(evt.Id, out var evtCategory))
                    continue;

                if (!string.Equals(evtCategory, category, StringComparison.InvariantCultureIgnoreCase))
                    continue;

                recommended.Add(evt);
                seen.Add(evt.Id);

                // Early exit once we have enough recommendations
                if (recommended.Count == take)
                    return recommended;
            }
        }

        // Backfill: if personalisation yielded insufficient results (e.g., limited matching events),
        // fill remaining slots with earliest upcoming events to ensure consistent result count
        if (recommended.Count < take)
        {
            foreach (var evt in upcomingEvents.OrderBy(e => e.StartsAt))
            {
                if (seen.Contains(evt.Id))
                    continue;

                recommended.Add(evt);
                if (recommended.Count == take)
                    break;
            }
        }

        return recommended;
    }

    private sealed class UserSearchProfile
    {
        private readonly object _sync = new();

        public Dictionary<string, int> CategoryScores { get; } =
            new(StringComparer.InvariantCultureIgnoreCase);

        private readonly Queue<string> _recentKeywords = new();

        public bool IsEmpty
        {
            get
            {
                lock (_sync)
                {
                    return CategoryScores.Count == 0 && _recentKeywords.Count == 0;
                }
            }
        }

        public void AddCategorySignal(string category)
        {
            lock (_sync)
            {
                // Each hit bumps the score so favourite categories float to the top quickly.
                if (!CategoryScores.TryGetValue(category, out var score))
                {
                    CategoryScores[category] = 1;
                }
                else
                {
                    CategoryScores[category] = score + 1;
                }
            }
        }

        public void AddKeyword(string keyword)
        {
            var normalised = keyword.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(normalised))
                return;

            lock (_sync)
            {
                _recentKeywords.Enqueue(normalised);
                if (_recentKeywords.Count > MaxSearchHistory)
                {
                    // Keep only the freshest queries to stop the profile drifting too far into history.
                    _recentKeywords.Dequeue();
                }
            }
        }
    }
}
