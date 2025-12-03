namespace CivicConnect.Models.Domain;

// Represents a status change or workflow step for a service request.
public sealed class ServiceRequestHistoryEntry
{
    public ServiceRequestHistoryEntry(DateTimeOffset timestamp, ServiceRequestStatus status, string note)
    {
        Timestamp = timestamp;
        Status = status;
        Note = note ?? string.Empty;
    }

    public DateTimeOffset Timestamp { get; }

    public ServiceRequestStatus Status { get; }

    public string Note { get; }
}
