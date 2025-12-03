using System.Collections.Generic;

namespace CivicConnect.Models.ViewModels.Events;

// ViewModel for the events index page showing upcoming and recent events
public sealed class EventsIndexVm
{
    public IReadOnlyList<EventCardVm> UpcomingEvents { get; init; } = Array.Empty<EventCardVm>();
    public SortedDictionary<DateOnly, IReadOnlyList<EventCardVm>> UpcomingEventsByDate { get; init; } = new();
    public IReadOnlyList<EventCardVm> RecentEvents { get; init; } = Array.Empty<EventCardVm>();
    public IReadOnlyList<EventCardVm> RecommendedEvents { get; init; } = Array.Empty<EventCardVm>();

    public IReadOnlyList<string> CategoryFilters { get; init; } = Array.Empty<string>();
    public string? UpcomingMinDateIso { get; init; }
    public string? UpcomingMaxDateIso { get; init; }
}
