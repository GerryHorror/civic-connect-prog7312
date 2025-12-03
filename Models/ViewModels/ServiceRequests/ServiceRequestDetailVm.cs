namespace CivicConnect.Models.ViewModels.ServiceRequests;

// Detailed view model for a single service request including history timeline.
public sealed class ServiceRequestDetailVm
{
    public Guid RequestId { get; init; }

    public string ReferenceCode { get; init; } = string.Empty;

    public string CitizenName { get; init; } = string.Empty;

    public string Category { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string PriorityLabel { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public DateTimeOffset DateCreated { get; init; }

    public IReadOnlyList<ServiceRequestHistoryVm> History { get; init; } = Array.Empty<ServiceRequestHistoryVm>();
}
