using CivicConnect.Models.Domain;

namespace CivicConnect.Services.Abstractions;

public interface IEventRepository
{
    Task<IReadOnlyList<AdminEvent>> ListUpcomingAsync(DateTimeOffset from, int take, CancellationToken ct);
    Task<IReadOnlyList<AdminEvent>> ListPastAsync(DateTimeOffset to, int take, CancellationToken ct);
    Task<AdminEvent?> GetAsync(Guid id, CancellationToken ct);
    Task AddAsync(AdminEvent adminEvent, CancellationToken ct);
    Task UpdateAsync(AdminEvent adminEvent, CancellationToken ct);
    Task DeleteAsync(AdminEvent adminEvent, CancellationToken ct);
}
