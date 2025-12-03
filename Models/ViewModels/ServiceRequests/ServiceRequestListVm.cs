namespace CivicConnect.Models.ViewModels.ServiceRequests;

// View model for the Service Request Status index page.
public sealed class ServiceRequestListVm
{
    public string CitizenName { get; init; } = string.Empty;

    public string SelectedCategory { get; init; } = string.Empty;

    public string SelectedStatus { get; init; } = string.Empty;

    public IReadOnlyList<string> AvailableCategories { get; init; } = Array.Empty<string>();

    public IReadOnlyList<string> AvailableStatuses { get; init; } = Array.Empty<string>();

    public IReadOnlyList<ServiceRequestListItemVm> Requests { get; init; } = Array.Empty<ServiceRequestListItemVm>();

    public string TreeTraversalSummary { get; init; } = string.Empty;
}
