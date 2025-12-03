using CivicConnect.Models.Domain;

namespace CivicConnect.Services.Abstractions;

// Repository abstraction for retrieving and storing citizen service requests.
public interface IServiceRequestRepository
{
    Task<IReadOnlyCollection<ServiceRequest>> ListAsync(CancellationToken ct);

    Task<IReadOnlyCollection<ServiceRequest>> ListByUserAsync(string userName, CancellationToken ct);

    Task<ServiceRequest?> GetAsync(Guid id, CancellationToken ct);
    
    Task<ServiceRequest?> FindByIssueIdAsync(Guid issueId, CancellationToken ct);

    Task UpsertAsync(ServiceRequest request, CancellationToken ct);
}
