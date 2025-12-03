using System.Collections.Generic;
using System.Linq;
using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Events;
using CivicConnect.Services;
using CivicConnect.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CivicConnect.Controllers;

// Handles event viewing for all users
public sealed class EventsController : Controller
{
    private readonly IEventService _eventService;
    private readonly EventRecommendationService _recommendations;

    public EventsController(IEventService eventService, EventRecommendationService recommendations)
    {
        _eventService = eventService;
        _recommendations = recommendations;
    }

    // Shows the events page with upcoming and recent events
    // GET: /Events
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var organisedUpcoming = await _eventService.GetUpcomingOrganisedAsync(take: 50, ct);
        var recent = await _eventService.GetRecentAsync(take: 20, ct);

        var categories = new SortedSet<string>(EventCategoryClassifier.GetKnownCategories(), StringComparer.InvariantCultureIgnoreCase);
        foreach (var categoryKey in organisedUpcoming.EventsByCategory.Keys)
        {
            categories.Add(categoryKey);
        }

        var upcomingGroups = new SortedDictionary<DateOnly, IReadOnlyList<EventCardVm>>();
        var upcomingCards = new List<EventCardVm>();

        foreach (var (date, eventsOnDate) in organisedUpcoming.EventsByDate)
        {
            var cardsForDate = new List<EventCardVm>();
            foreach (var adminEvent in eventsOnDate)
            {
                var category = organisedUpcoming.CategoryByEventId.TryGetValue(adminEvent.Id, out var mappedCategory)
                    ? mappedCategory
                    : EventCategoryClassifier.DetermineCategory(adminEvent);

                var cardVm = MapToCardVm(adminEvent, category);
                cardsForDate.Add(cardVm);
                upcomingCards.Add(cardVm);
            }

            upcomingGroups[date] = cardsForDate;
        }

        var recentCards = recent.Select(e =>
        {
            var category = !string.IsNullOrWhiteSpace(e.Category) 
                ? e.Category 
                : EventCategoryClassifier.DetermineCategory(e);
            categories.Add(category);
            return MapToCardVm(e, category);
        }).ToList();

        var userKey = GetUserKey();
        var recommendedEvents = _recommendations
            .GetRecommendations(userKey, organisedUpcoming.FlatList, organisedUpcoming.CategoryByEventId, take: 3)
            .Select(evt =>
            {
                var evtCategory = organisedUpcoming.CategoryByEventId.TryGetValue(evt.Id, out var mapped)
                    ? mapped
                    : EventCategoryClassifier.DetermineCategory(evt);
                return MapToCardVm(evt, evtCategory);
            })
            .ToList();

        var vm = new EventsIndexVm
        {
            UpcomingEvents = upcomingCards,
            UpcomingEventsByDate = upcomingGroups,
            RecentEvents = recentCards,
            RecommendedEvents = recommendedEvents,
            CategoryFilters = categories.ToList(),
            UpcomingMinDateIso = organisedUpcoming.EventsByDate.Count > 0
                ? organisedUpcoming.EventsByDate.Keys.First().ToString("yyyy-MM-dd")
                : null,
            UpcomingMaxDateIso = organisedUpcoming.EventsByDate.Count > 0
                ? organisedUpcoming.EventsByDate.Keys.Last().ToString("yyyy-MM-dd")
                : null
        };

        return View(vm);
    }

    // Returns event details as JSON for modal display
    // GET: /Events/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
    {
        var events = await _eventService.GetUpcomingAsync(take: 100, ct);
        var evt = events.FirstOrDefault(e => e.Id == id);

        if (evt is null)
        {
            var recentEvents = await _eventService.GetRecentAsync(take: 100, ct);
            evt = recentEvents.FirstOrDefault(e => e.Id == id);
        }

        if (evt is null)
        {
            return NotFound(new { error = "Event not found" });
        }

        var category = !string.IsNullOrWhiteSpace(evt.Category) 
            ? evt.Category 
            : EventCategoryClassifier.DetermineCategory(evt);
        var vm = new EventCardVm
        {
            Id = evt.Id,
            Title = evt.Title,
            Description = evt.Description,
            Location = evt.Location,
            StartsAt = evt.StartsAt,
            EndsAt = evt.EndsAt,
            ImagePath = evt.ImagePath,
            Category = category,
            SearchIndex = BuildSearchIndex(evt, category)
        };

        return Json(vm);
    }

    [HttpPost]
    public async Task<IActionResult> RecordSearch([FromBody] SearchTelemetryDto dto, CancellationToken ct)
    {
        var userKey = GetUserKey();
        if (string.IsNullOrWhiteSpace(userKey))
        {
            return BadRequest();
        }

        var organisedUpcoming = await _eventService.GetUpcomingOrganisedAsync(take: 50, ct);
        var upcomingMap = organisedUpcoming.FlatList.ToDictionary(e => e.Id, e => e);

        var matchedEvents = new List<AdminEvent>();
        if (dto.VisibleEventIds is not null)
        {
            foreach (var idString in dto.VisibleEventIds)
            {
                if (Guid.TryParse(idString, out var eventId) && upcomingMap.TryGetValue(eventId, out var adminEvent))
                {
                    matchedEvents.Add(adminEvent);
                }
            }
        }

        _recommendations.RecordSearch(
            userKey,
            dto.SearchTerm,
            dto.Category,
            matchedEvents,
            organisedUpcoming.CategoryByEventId);

        var recommended = _recommendations
            .GetRecommendations(userKey, organisedUpcoming.FlatList, organisedUpcoming.CategoryByEventId, take: 3)
            .Select(evt =>
            {
                var evtCategory = organisedUpcoming.CategoryByEventId.TryGetValue(evt.Id, out var mapped)
                    ? mapped
                    : EventCategoryClassifier.DetermineCategory(evt);
                return MapToRecommendationDto(evt, evtCategory);
            })
            .ToList();

        return Json(new { recommendations = recommended });
    }

    [HttpGet]
    public async Task<IActionResult> Recommendations(CancellationToken ct)
    {
        var userKey = GetUserKey();
        if (string.IsNullOrWhiteSpace(userKey))
        {
            return Json(new { recommendations = Array.Empty<object>() });
        }

        var organisedUpcoming = await _eventService.GetUpcomingOrganisedAsync(take: 50, ct);

        var recommended = _recommendations
            .GetRecommendations(userKey, organisedUpcoming.FlatList, organisedUpcoming.CategoryByEventId, take: 3)
            .Select(evt =>
            {
                var evtCategory = organisedUpcoming.CategoryByEventId.TryGetValue(evt.Id, out var mapped)
                    ? mapped
                    : EventCategoryClassifier.DetermineCategory(evt);
                return MapToRecommendationDto(evt, evtCategory);
            })
            .ToList();

        return Json(new { recommendations = recommended });
    }

    private static EventCardVm MapToCardVm(AdminEvent evt, string category)
    {
        return new EventCardVm
        {
            Id = evt.Id,
            Title = evt.Title,
            Description = evt.Description,
            Location = evt.Location,
            StartsAt = evt.StartsAt,
            EndsAt = evt.EndsAt,
            ImagePath = evt.ImagePath,
            Category = category,
            SearchIndex = BuildSearchIndex(evt, category)
        };
    }

    private static RecommendationDto MapToRecommendationDto(AdminEvent evt, string category)
    {
        var localStart = evt.StartsAt.ToLocalTime();
        return new RecommendationDto
        {
            Id = evt.Id,
            Title = evt.Title,
            Location = evt.Location,
            DateLabel = localStart.ToString("MMM dd, yyyy"),
            TimeLabel = localStart.ToString("h:mm tt"),
            Category = category,
            Description = evt.Description,
            ImagePath = evt.ImagePath,
            StartIso = evt.StartsAt.ToString("o"),
            SearchIndex = BuildSearchIndex(evt, category)
        };
    }

    private static string BuildSearchIndex(AdminEvent evt, string category)
    {
        var values = new List<string?>
        {
            evt.Title,
            evt.Description,
            evt.Location,
            category
        };

        return string.Join(' ', values.Where(v => !string.IsNullOrWhiteSpace(v)));
    }

    private string GetUserKey()
    {
        if (User?.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(User.Identity.Name))
        {
            return User.Identity.Name;
        }

        return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "_anonymous";
    }

    public sealed class SearchTelemetryDto
    {
        public string? SearchTerm { get; init; }
        public string? Category { get; init; }
        public IReadOnlyList<string>? VisibleEventIds { get; init; }
    }

    public sealed class RecommendationDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? Location { get; init; }
        public string DateLabel { get; init; } = string.Empty;
        public string TimeLabel { get; init; } = string.Empty;
        public string Category { get; init; } = string.Empty;
        public string? Description { get; init; }
        public string? ImagePath { get; init; }
        public string StartIso { get; init; } = string.Empty;
        public string SearchIndex { get; init; } = string.Empty;
    }
}