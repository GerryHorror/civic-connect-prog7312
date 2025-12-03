namespace CivicConnect.Models.Domain;

// Represents the lifecycle status of a citizen service request.
public enum ServiceRequestStatus
{
    New = 0,
    Received = 1,
    InProgress = 2,
    PendingReview = 3,
    Resolved = 4,
    Archived = 5
}

// Extension methods for ServiceRequestStatus enum.
public static class ServiceRequestStatusExtensions
{
    // Gets the display name for the service request status with proper spacing.
    public static string ToDisplayString(this ServiceRequestStatus status)
    {
        return status switch
        {
            ServiceRequestStatus.New => "New",
            ServiceRequestStatus.Received => "Received",
            ServiceRequestStatus.InProgress => "In Progress",
            ServiceRequestStatus.PendingReview => "Pending Review",
            ServiceRequestStatus.Resolved => "Resolved",
            ServiceRequestStatus.Archived => "Archived",
            _ => status.ToString()
        };
    }

    // Converts IssueStatus to ServiceRequestStatus.
    public static ServiceRequestStatus FromIssueStatus(IssueStatus issueStatus)
    {
        return (ServiceRequestStatus)(int)issueStatus;
    }

    // Converts ServiceRequestStatus back to IssueStatus for bidirectional sync.
    public static IssueStatus ToIssueStatus(this ServiceRequestStatus status)
    {
        return (IssueStatus)(int)status;
    }
}
