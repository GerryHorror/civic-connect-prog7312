namespace CivicConnect.Models.Domain;

// Represents the lifecycle status of a reported issue.
public enum IssueStatus
{
    New = 0,
    Received = 1,
    InProgress = 2,
    PendingReview = 3,
    Resolved = 4,
    Archived = 5
}

// Extension methods for IssueStatus enum.
public static class IssueStatusExtensions
{
    // Gets the display name for the issue status with proper spacing.
    public static string ToDisplayString(this IssueStatus status)
    {
        return status switch
        {
            IssueStatus.New => "New",
            IssueStatus.Received => "Received",
            IssueStatus.InProgress => "In Progress",
            IssueStatus.PendingReview => "Pending Review",
            IssueStatus.Resolved => "Resolved",
            IssueStatus.Archived => "Archived",
            _ => status.ToString()
        };
    }
}
