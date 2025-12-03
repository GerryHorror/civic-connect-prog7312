namespace CivicConnect.Models.ViewModels.ServiceRequests;

// View model for displaying top-priority service requests in heap-based admin panel
// Shows minimal information focused on priority and status
public sealed class TopPriorityRequestVm
{
    public Guid RequestId { get; init; }
    public string ReferenceCode { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public int PriorityLevel { get; init; }
    public string PriorityLabel { get; init; } = string.Empty;
    public int HeapRank { get; init; }
    public DateTimeOffset DateCreated { get; init; }
}
