namespace CivicConnect.Models.ViewModels.ServiceRequests;

// Represents a single row in the Service Request Status list view.
public sealed class ServiceRequestListItemVm
{
    public Guid RequestId { get; init; }

    public string ReferenceCode { get; init; } = string.Empty;

    public string Category { get; init; } = string.Empty;

    public string PriorityLabel { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public DateTimeOffset DateCreated { get; init; }

    public string HeapRankExplanation { get; init; } = string.Empty;
}
