using System.Collections.Generic;
using CivicConnect.Models.Domain;

namespace CivicConnect.Services.Abstractions;

public interface IEventService
{
    Task<IReadOnlyList<AdminEvent>> GetUpcomingAsync(int take, CancellationToken ct);
    Task<IReadOnlyList<AdminEvent>> GetRecentAsync(int take, CancellationToken ct);
    Task<(bool Ok, string? Error, AdminEvent? Value)> CreateAsync(AdminEventInput input, CancellationToken ct);
    Task<(bool Ok, string? Error)> UpdateAsync(Guid id, AdminEventInput input, CancellationToken ct);
    Task<(bool Ok, string? Error)> DeleteAsync(Guid id, CancellationToken ct);
    Task<OrganisedEvents> GetUpcomingOrganisedAsync(int take, CancellationToken ct);
}

public sealed record AdminEventInput(
    string Title,
    string? Description,
    string? Location,
    string Category,
    DateTimeOffset StartsAt,
    DateTimeOffset? EndsAt,
    string? ImagePath = null);

public sealed record OrganisedEvents(
    IReadOnlyList<AdminEvent> FlatList,
    SortedDictionary<DateOnly, IReadOnlyList<AdminEvent>> EventsByDate,
    IReadOnlyDictionary<string, IReadOnlyList<AdminEvent>> EventsByCategory,
    IReadOnlyDictionary<Guid, string> CategoryByEventId);
