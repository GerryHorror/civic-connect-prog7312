using System.Collections.Generic;
using CivicConnect.Models.Domain;

namespace CivicConnect.Services;

// Builds service request projections from issue data so that Part 3 views stay in sync with "My Issues".
internal static class ServiceRequestFactory
{
    public static ServiceRequest FromIssue(Issue issue, string citizenName, int progress)
    {
        if (issue is null) throw new ArgumentNullException(nameof(issue));
        // Use the issue's explicit status instead of deriving from progress
        var status = ServiceRequestStatusExtensions.FromIssueStatus(issue.Status);

        // Create initial history with only the actual creation event
        // Additional history entries will be added as real status changes occur
        var initialHistory = new List<ServiceRequestHistoryEntry>
        {
            new ServiceRequestHistoryEntry(issue.CreatedAt, ServiceRequestStatus.New, "Issue submitted by citizen.")
        };

        return new ServiceRequest(
            requestId: issue.Id,
            citizenName: citizenName,
            category: issue.Category,
            description: $"{issue.Description} (reported at {issue.Location})",
            priorityLevel: ToServicePriorityLevel(issue.Priority.Value),
            status: status,
            dateCreated: issue.CreatedAt,
            history: initialHistory,
            issueId: issue.Id);
    }

    // Maps progress percentage to service request status.
    // Progress thresholds represent business logic milestones:
    // - 0%: New (freshly submitted, not yet acknowledged)
    // - 1-39%: Received (acknowledged by staff, initial assessment underway)
    // - 40-74%: InProgress (actively being worked on, significant progress made)
    // - 75-99%: PendingReview (work complete, awaiting final verification/approval)
    // - 100%: Resolved (fully complete and closed)
    // These thresholds allow for flexible progress tracking whilst maintaining clear status boundaries.
    public static ServiceRequestStatus MapProgressToStatus(int progress)
    {
        if (progress >= 100) return ServiceRequestStatus.Resolved;
        if (progress >= 75) return ServiceRequestStatus.PendingReview;
        if (progress >= 40) return ServiceRequestStatus.InProgress;
        if (progress > 0) return ServiceRequestStatus.Received;
        return ServiceRequestStatus.New;
    }

    // Maps ServiceRequestStatus enum to progress percentage for bidirectional synchronisation.
    // These percentages represent the typical completion level at each status:
    // - New (0%): No work has begun
    // - Received (20%): Acknowledged and triaged
    // - InProgress (50%): Halfway through expected work
    // - PendingReview (80%): Work complete, final checks remain
    // - Resolved/Archived (100%): Fully complete
    // This allows progress sliders and status dropdowns to stay synchronised in the UI.
    public static int MapStatusToProgress(ServiceRequestStatus status)
    {
        return status switch
        {
            ServiceRequestStatus.New => 0,
            ServiceRequestStatus.Received => 20,
            ServiceRequestStatus.InProgress => 50,
            ServiceRequestStatus.PendingReview => 80,
            ServiceRequestStatus.Resolved => 100,
            ServiceRequestStatus.Archived => 100,
            _ => 0
        };
    }

    // Maps IssueStatus enum to progress percentage for bidirectional synchronisation.
    // Uses identical thresholds to ServiceRequestStatus to maintain consistency between
    // the "My Issues" (Part 2) and "Service Requests" (Part 3) views.
    public static int MapIssueStatusToProgress(IssueStatus status)
    {
        return status switch
        {
            IssueStatus.New => 0,
            IssueStatus.Received => 20,
            IssueStatus.InProgress => 50,
            IssueStatus.PendingReview => 80,
            IssueStatus.Resolved => 100,
            IssueStatus.Archived => 100,
            _ => 0
        };
    }

    // Converts issue priority (scale 1-10) to service priority level (scale 1-5).
    // Mapping rationale:
    // - Issues 8-10 → Priority 5 (Critical): Immediate safety hazards, infrastructure failures
    // - Issues 6-7 → Priority 4 (High): Significant problems requiring urgent attention
    // - Issues 4-5 → Priority 3 (Medium): Standard concerns needing timely resolution
    // - Issues 2-3 → Priority 2 (Low): Minor inconveniences with flexible timelines
    // - Issue 1 → Priority 1 (Minimal): Cosmetic issues or suggestions
    // This consolidation reduces priority granularity for service request workflows.
    public static int ToServicePriorityLevel(int issuePriority)
    {
        if (issuePriority >= 8) return 5;
        if (issuePriority >= 6) return 4;
        if (issuePriority >= 4) return 3;
        if (issuePriority >= 2) return 2;
        return 1;
    }
}
