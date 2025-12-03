using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CivicConnect.Infrastructure.Data;

public sealed class EventRepository : IEventRepository
{
    private readonly CivicConnectDbContext _dbContext;

    public EventRepository(CivicConnectDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<AdminEvent>> ListUpcomingAsync(DateTimeOffset from, int take, CancellationToken ct)
    {
        return await _dbContext.AdminEvents
            .AsNoTracking()
            .Where(e => e.StartsAt >= from)
            .OrderBy(e => e.StartsAt)
            .Take(take)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AdminEvent>> ListPastAsync(DateTimeOffset to, int take, CancellationToken ct)
    {
        return await _dbContext.AdminEvents
            .AsNoTracking()
            .Where(e => e.StartsAt < to)
            .OrderByDescending(e => e.StartsAt)
            .Take(take)
            .ToListAsync(ct);
    }

    public Task<AdminEvent?> GetAsync(Guid id, CancellationToken ct)
        => _dbContext.AdminEvents.SingleOrDefaultAsync(e => e.Id == id, ct);

    public async Task AddAsync(AdminEvent adminEvent, CancellationToken ct)
    {
        await _dbContext.AdminEvents.AddAsync(adminEvent, ct);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(AdminEvent adminEvent, CancellationToken ct)
    {
        _dbContext.AdminEvents.Update(adminEvent);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(AdminEvent adminEvent, CancellationToken ct)
    {
        _dbContext.AdminEvents.Remove(adminEvent);
        await _dbContext.SaveChangesAsync(ct);
    }
}
