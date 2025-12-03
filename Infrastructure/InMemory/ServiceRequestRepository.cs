using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;

namespace CivicConnect.Infrastructure.InMemory;

public sealed class ServiceRequestRepository : IServiceRequestRepository
{
    private readonly ServiceRequestMemoryStore _store;

    public ServiceRequestRepository(ServiceRequestMemoryStore store) => _store = store;

    public Task<IReadOnlyCollection<ServiceRequest>> ListAsync(CancellationToken ct) =>
        Task.FromResult(_store.SnapshotAll());

    public Task<IReadOnlyCollection<ServiceRequest>> ListByUserAsync(string userName, CancellationToken ct) =>
        Task.FromResult(_store.SnapshotByCitizen(userName));

    public Task<ServiceRequest?> GetAsync(Guid id, CancellationToken ct)
    {
        _store.TryGet(id, out var request);
        return Task.FromResult(request);
    }
    
    public Task<ServiceRequest?> FindByIssueIdAsync(Guid issueId, CancellationToken ct)
    {
        _store.TryGetByIssueId(issueId, out var request);
        return Task.FromResult(request);
    }

    public Task UpsertAsync(ServiceRequest request, CancellationToken ct)
    {
        _store.Upsert(request);
        return Task.CompletedTask;
    }
}
