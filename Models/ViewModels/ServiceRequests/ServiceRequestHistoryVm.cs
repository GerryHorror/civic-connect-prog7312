namespace CivicConnect.Models.ViewModels.ServiceRequests;

public sealed class ServiceRequestHistoryVm
{
    public DateTimeOffset Timestamp { get; init; }

    public string Status { get; init; } = string.Empty;

    public string Note { get; init; } = string.Empty;
}
