using System.Collections.Generic;
using System.Collections.ObjectModel;
using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;

namespace CivicConnect.Services;

public sealed class EventService : IEventService
{
    private readonly IEventRepository _repo;
    private readonly EventNotificationQueue _notificationQueue;

    public EventService(IEventRepository repo, EventNotificationQueue notificationQueue)
    {
        _repo = repo;
        _notificationQueue = notificationQueue;
    }

    public Task<IReadOnlyList<AdminEvent>> GetUpcomingAsync(int take, CancellationToken ct)
    {
        var size = NormaliseTake(take);
        return _repo.ListUpcomingAsync(DateTimeOffset.UtcNow, size, ct);
    }

    public Task<IReadOnlyList<AdminEvent>> GetRecentAsync(int take, CancellationToken ct)
    {
        var size = NormaliseTake(take);
        return _repo.ListPastAsync(DateTimeOffset.UtcNow, size, ct);
    }

    public async Task<OrganisedEvents> GetUpcomingOrganisedAsync(int take, CancellationToken ct)
    {
        var events = await GetUpcomingAsync(take, ct);

        var byDateWorking = new SortedDictionary<DateOnly, List<AdminEvent>>();
        var byCategoryWorking = new Dictionary<string, List<AdminEvent>>(StringComparer.InvariantCultureIgnoreCase);
        var categoryMap = new Dictionary<Guid, string>();

        // Dual-axis categorisation strategy: organise events by BOTH date AND category simultaneously.
        // Rationale for dual grouping:
        // - Date grouping (byDateWorking): Enables "diary view" UI showing events grouped by day
        // - Category grouping (byCategoryWorking): Enables category filters without re-querying database
        // Why both? Different UI views need different organisations (calendar vs filter list)
        // Data structure choices:
        // - SortedDictionary<DateOnly, ...>: Maintains chronological order automatically
        // - Dictionary<string, ...>: Case-insensitive category lookup
        // Performance: Single-pass bucketing (O(n)) avoids multiple LINQ GroupBy operations
        foreach (var adminEvent in events)
        {
            // Date bucketing: Convert UTC timestamp to local date for user's timezone.
            // Groups events that start on the same calendar day (ignoring time).
            // Example: Two events at 08:00 and 20:00 on 15th March both map to DateOnly(2025-03-15)
            var localStartDate = adminEvent.StartsAt.ToLocalTime().Date;
            var dateKey = DateOnly.FromDateTime(localStartDate);

            if (!byDateWorking.TryGetValue(dateKey, out var dateList))
            {
                dateList = new List<AdminEvent>();
                byDateWorking[dateKey] = dateList;
            }
            dateList.Add(adminEvent);

            // Category assignment with fallback: Use explicit category if provided,
            // otherwise infer from event title/description using classifier.
            // This ensures all events have categories for filtering, even if admin didn't set one.
            // Trade-off: Classifier adds computation but keeps UI filters populated.
            var category = !string.IsNullOrWhiteSpace(adminEvent.Category)
                ? adminEvent.Category
                : EventCategoryClassifier.DetermineCategory(adminEvent);
            categoryMap[adminEvent.Id] = category;

            // Category bucketing: Group events for filter dropdown population
            if (!byCategoryWorking.TryGetValue(category, out var categoryList))
            {
                categoryList = new List<AdminEvent>();
                byCategoryWorking[category] = categoryList;
            }
            categoryList.Add(adminEvent);
        }

        // Lock down the working collections behind read-only wrappers to guard
        // against accidental mutation once returned from the service.
        var byDate = new SortedDictionary<DateOnly, IReadOnlyList<AdminEvent>>();
        foreach (var (date, list) in byDateWorking)
        {
            byDate[date] = new ReadOnlyCollection<AdminEvent>(list);
        }

        var byCategory = new Dictionary<string, IReadOnlyList<AdminEvent>>(StringComparer.InvariantCultureIgnoreCase);
        foreach (var (category, list) in byCategoryWorking)
        {
            byCategory[category] = new ReadOnlyCollection<AdminEvent>(list);
        }

        var readOnlyCategoryMap = new ReadOnlyDictionary<Guid, string>(categoryMap);

        return new OrganisedEvents(events, byDate, byCategory, readOnlyCategoryMap);
    }

    public async Task<(bool Ok, string? Error, AdminEvent? Value)> CreateAsync(AdminEventInput input, CancellationToken ct)
    {
        var validation = Validate(input);
        if (validation is not null)
        {
            return (false, validation, null);
        }

        var now = DateTimeOffset.UtcNow;
        var adminEvent = new AdminEvent
        {
            Id = Guid.NewGuid(),
            Title = input.Title.Trim(),
            Description = input.Description?.Trim(),
            Location = input.Location?.Trim(),
            Category = input.Category.Trim(),
            StartsAt = input.StartsAt,
            EndsAt = input.EndsAt,
            ImagePath = input.ImagePath,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _repo.AddAsync(adminEvent, ct);

        // Enqueue multiple reminder notifications for this event
        // The priority queue will process them in chronological order (earliest reminders first)
        // This ensures users get notified days in advance, not just when events start
        _notificationQueue.EnqueueEventReminders(adminEvent);

        return (true, null, adminEvent);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(Guid id, AdminEventInput input, CancellationToken ct)
    {
        var validation = Validate(input);
        if (validation is not null)
        {
            return (false, validation);
        }

        var adminEvent = await _repo.GetAsync(id, ct);
        if (adminEvent is null)
        {
            return (false, "Event not found.");
        }

        adminEvent.Title = input.Title.Trim();
        adminEvent.Description = input.Description?.Trim();
        adminEvent.Location = input.Location?.Trim();
        adminEvent.Category = input.Category.Trim();
        adminEvent.StartsAt = input.StartsAt;
        adminEvent.EndsAt = input.EndsAt;
        adminEvent.ImagePath = input.ImagePath;
        adminEvent.UpdatedAt = DateTimeOffset.UtcNow;

        await _repo.UpdateAsync(adminEvent, ct);

        // Remove old notifications and reschedule with the updated event time
        // This ensures the priority queue has the correct reminder times
        if (_notificationQueue.IsEnqueued(id))
        {
            _notificationQueue.Remove(id);
        }
        _notificationQueue.EnqueueEventReminders(adminEvent);

        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> DeleteAsync(Guid id, CancellationToken ct)
    {
        var adminEvent = await _repo.GetAsync(id, ct);
        if (adminEvent is null)
        {
            return (false, "Event not found.");
        }

        await _repo.DeleteAsync(adminEvent, ct);

        // Remove from notification queue since the event is being deleted
        _notificationQueue.Remove(id);

        return (true, null);
    }

    private static int NormaliseTake(int take) => take <= 0 ? 10 : Math.Min(take, 100);

    private static string? Validate(AdminEventInput input)
    {
        if (input is null) return "Event details are required.";
        if (string.IsNullOrWhiteSpace(input.Title)) return "Title is required.";
        if (input.Title.Length > 160) return "Title is too long.";
        if (input.Description is { Length: > 2000 }) return "Description is too long.";
        if (input.Location is { Length: > 200 }) return "Location is too long.";
        if (input.EndsAt.HasValue && input.EndsAt < input.StartsAt) return "End date must be after the start.";
        if (input.StartsAt < DateTimeOffset.UtcNow.AddYears(-1)) return "Start date looks incorrect.";
        if (input.StartsAt > DateTimeOffset.UtcNow.AddYears(5)) return "Start date is too far in the future.";
        return null;
    }
}
