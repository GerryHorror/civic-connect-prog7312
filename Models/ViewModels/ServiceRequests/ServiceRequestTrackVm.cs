namespace CivicConnect.Models.ViewModels.ServiceRequests;

// View model used to display traversal and MST results for a request.
public sealed class ServiceRequestTrackVm
{
    public Guid RequestId { get; init; }

    public string ReferenceCode { get; init; } = string.Empty;

    public string CitizenName { get; init; } = string.Empty;

    public string CurrentStatus { get; init; } = string.Empty;

    public IReadOnlyList<string> TraversalRoute { get; init; } = Array.Empty<string>();

    public IReadOnlyList<string> MstEdges { get; init; } = Array.Empty<string>();

    public IReadOnlyList<string> OptimizationNodes { get; init; } = Array.Empty<string>();

    public int OptimizationTotalCost { get; init; }

    public string HeapPriorityExplanation { get; init; } = string.Empty;
}
