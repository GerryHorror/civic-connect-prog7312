using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.ServiceRequests;

namespace CivicConnect.Services.Abstractions;

public interface IServiceRequestService
{
    Task<ServiceRequestListVm> GetListAsync(string userName, bool isAdmin, string? categoryFilter, string? statusFilter, CancellationToken ct);

    Task<ServiceRequestDetailVm?> GetDetailsAsync(Guid id, CancellationToken ct);

    Task<ServiceRequestTrackVm?> TrackAsync(Guid id, CancellationToken ct);

    Task<List<TopPriorityRequestVm>> GetTopPriorityAsync(int count, CancellationToken ct);
}
