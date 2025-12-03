namespace CivicConnect.Models.Domain;

// Represents a citizen service request that can be tracked through multiple workflow stages.
public sealed class ServiceRequest
{
    private readonly List<ServiceRequestHistoryEntry> _history;

    public ServiceRequest(
        Guid requestId,
        string citizenName,
        Category category,
        string description,
        int priorityLevel,
        ServiceRequestStatus status,
        DateTimeOffset dateCreated,
        IEnumerable<ServiceRequestHistoryEntry>? history = null,
        Guid? issueId = null)
    {
        if (string.IsNullOrWhiteSpace(citizenName))
            throw new ArgumentException("Citizen name is required.", nameof(citizenName));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));
        if (priorityLevel < 1 || priorityLevel > 5)
            throw new ArgumentOutOfRangeException(nameof(priorityLevel), "Priority level must be between 1 and 5.");

        RequestId = requestId;
        CitizenName = citizenName.Trim();
        Category = category;
        Description = description.Trim();
        PriorityLevel = priorityLevel;
        Status = status;
        DateCreated = dateCreated;
        IssueId = issueId;
        _history = history?.ToList() ?? new List<ServiceRequestHistoryEntry>();
        if (_history.Count == 0)
        {
            _history.Add(new ServiceRequestHistoryEntry(dateCreated, status, "Request submitted"));
        }
    }

    public Guid RequestId { get; }

    public string CitizenName { get; }

    public Category Category { get; }

    public string Description { get; }

    public int PriorityLevel { get; }

    public ServiceRequestStatus Status { get; private set; }

    public DateTimeOffset DateCreated { get; }
    
    public Guid? IssueId { get; }

    public IReadOnlyList<ServiceRequestHistoryEntry> History => _history;

    public string ReferenceCode => RequestId.ToString("N")[..8].ToUpperInvariant();

    // Immutability pattern: Creates new ServiceRequest instance instead of modifying existing one.
    // Design rationale:
    // - Immutable domain models prevent accidental state corruption
    // - Thread-safety: No shared mutable state means concurrent reads are safe
    // - History preservation: Old versions remain intact for audit trails
    // - Predictable behaviour: Callers can't mutate objects after passing them around
    // Trade-offs:
    // - Memory: Each update allocates new instance (~200 bytes) vs mutating in-place
    // - Performance: Acceptable for infrequent updates (status changes happen ~5 times per request)
    // - Garbage collection: Short-lived objects are cheap to collect (Gen0)
    // Alternative rejected: Mutable properties would require defensive copying everywhere
    public ServiceRequest UpdateStatus(ServiceRequestStatus newStatus, string note, DateTimeOffset? timestamp = null)
    {
        // Build new history list by copying existing entries and appending new status change
        var entries = new List<ServiceRequestHistoryEntry>(_history)
        {
            new ServiceRequestHistoryEntry(timestamp ?? DateTimeOffset.UtcNow, newStatus, note)
        };

        // Return new immutable instance with updated status and expanded history
        return new ServiceRequest(
            RequestId,
            CitizenName,
            Category,
            Description,
            PriorityLevel,
            newStatus,
            DateCreated,
            entries,
            IssueId);
    }

    // Updates priority level following same immutability pattern as UpdateStatus.
    // Validates priority range (1-5) to maintain data integrity.
    public ServiceRequest UpdatePriority(int newPriorityLevel, string note, DateTimeOffset? timestamp = null)
    {
        if (newPriorityLevel < 1 || newPriorityLevel > 5)
            throw new ArgumentOutOfRangeException(nameof(newPriorityLevel), "Priority level must be between 1 and 5.");

        // Append priority change to history whilst preserving current status
        var entries = new List<ServiceRequestHistoryEntry>(_history)
        {
            new ServiceRequestHistoryEntry(timestamp ?? DateTimeOffset.UtcNow, Status, note)
        };

        // Return new immutable instance with updated priority
        return new ServiceRequest(
            RequestId,
            CitizenName,
            Category,
            Description,
            newPriorityLevel,
            Status,
            DateCreated,
            entries,
            IssueId);
    }
}
