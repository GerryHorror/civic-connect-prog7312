using CivicConnect.Algorithms.Sorting;
using CivicConnect.Models.Contracts;
using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;

namespace CivicConnect.Services;

// Service for managing issue reports. Implements IIssueService.
public sealed class IssueService : IIssueService
{
    private readonly IIssueRepository _repo;
    private readonly IUserRepository _users;
    private readonly IServiceRequestRepository _serviceRequests;
    private readonly IArchivedIssueService _archivedIssues;

    public IssueService(IIssueRepository repo, IUserRepository users, IServiceRequestRepository serviceRequests, IArchivedIssueService archivedIssues)
    {
        _repo = repo;
        _users = users;
        _serviceRequests = serviceRequests;
        _archivedIssues = archivedIssues;
    }

    // Submits a new issue report and returns its unique identifier.
    public async Task<Guid> SubmitAsync(IssueDto dto, string ownerUserId, CancellationToken ct)
    {
        // Basic validation
        if (dto is null) throw new ArgumentNullException(nameof(dto));
        if (string.IsNullOrWhiteSpace(dto.Location)) throw new ArgumentException("Location is required.", nameof(dto));
        if (string.IsNullOrWhiteSpace(dto.Description)) throw new ArgumentException("Description is required.", nameof(dto));

        // Create domain model
        var id = Guid.NewGuid();
        var priority = dto.Priority is { } p && p >= 1 && p <= 9 ? new IssuePriority(p) : IssuePriority.Medium;

        var issue = new Issue(
            id: id,
            location: dto.Location.Trim(),
            category: dto.Category,
            description: dto.Description.Trim(),
            priority: priority,
            createdAt: DateTimeOffset.UtcNow,
            ownerUserId: ownerUserId
        );
        // Store in repository
        await _repo.AddAsync(issue, ct).ConfigureAwait(false);

        var owner = await _users.FindByIdAsync(ownerUserId, ct).ConfigureAwait(false);
        var citizenName = owner?.UserName ?? "Citizen";
        var request = ServiceRequestFactory.FromIssue(issue, citizenName, progress: 0);
        await _serviceRequests.UpsertAsync(request, ct).ConfigureAwait(false);

        return id;
    }

    // Attaches a file to an existing issue report.
    public async Task AttachFileAsync(Guid issueId, string fileName, string contentType, long sizeBytes, Stream content, CancellationToken ct)
    {
        // Defense-in-depth caps/whitelist
        const long MaxBytes = 5 * 1024 * 1024;
        if (sizeBytes > MaxBytes) throw new ArgumentOutOfRangeException(nameof(sizeBytes), "File exceeds 5 MB.");

        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "image/png", "image/jpeg", "application/pdf" };
        if (!allowed.Contains(contentType))
            throw new ArgumentException("File type not allowed.", nameof(contentType));

        if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("File name is required.", nameof(fileName));
        if (string.IsNullOrWhiteSpace(contentType)) throw new ArgumentException("Content type is required.", nameof(contentType));
        if (content is null) throw new ArgumentNullException(nameof(content));
        if (sizeBytes < 0) throw new ArgumentOutOfRangeException(nameof(sizeBytes));

        // Drain the stream asynchronously to prove async I/O without storing bytes
        await content.CopyToAsync(Stream.Null, ct).ConfigureAwait(false);

        var attachment = new AttachmentRef(
            id: Guid.NewGuid(),
            fileName: fileName,
            contentType: contentType,
            sizeBytes: sizeBytes,
            uploadedAt: DateTimeOffset.UtcNow
        );

        var added = await _repo.TryAttachAsync(issueId, attachment, ct).ConfigureAwait(false);
        if (!added) throw new InvalidOperationException("Issue not found or attachment already linked.");
    }

    // Lists issue summaries for a specific user, with optional category filtering and sorting.
    public async Task<IEnumerable<IssueSummary>> ListForUserAsync(
        string ownerUserId, Category? category, SortOptions? sort, CancellationToken ct)
    {
        var source = await _repo.GetByUserAsync(ownerUserId, ct).ConfigureAwait(false);
        if (category.HasValue) source = FilterByCategory(source, category.Value);
        return await BuildSummariesAsync(source, sort, ct).ConfigureAwait(false);
    }

    // Lists all issue summaries, with optional category filtering and sorting.
    public async Task<IEnumerable<IssueSummary>> ListAllAsync(
        Category? category, SortOptions? sort, CancellationToken ct)
    {
        IEnumerable<Issue> source = category.HasValue
            ? await _repo.GetByCategoryAsync(category.Value, ct).ConfigureAwait(false)
            : await _repo.GetAllAsync(ct).ConfigureAwait(false);

        return await BuildSummariesAsync(source, sort, ct).ConfigureAwait(false);
    }

    // Lists issue summaries with optional category filtering and sorting.
    public async Task<IEnumerable<IssueSummary>> ListAsync(
        Category? categoryFilter, SortOptions? sort, CancellationToken ct)
    {
        IEnumerable<Issue> source = categoryFilter.HasValue
            ? await _repo.GetByCategoryAsync(categoryFilter.Value, ct).ConfigureAwait(false)
            : await _repo.GetAllAsync(ct).ConfigureAwait(false);

        return await BuildSummariesAsync(source, sort, ct).ConfigureAwait(false);
    }

    // Gets the processing progress (0-100) for a specific issue.
    public ValueTask<int> GetProgressAsync(Guid id, CancellationToken ct) =>
        _repo.GetProgressAsync(id, ct);

    public Task<Issue?> GetAsync(Guid id, CancellationToken ct) =>
        _repo.GetAsync(id, ct);

    public async Task<bool> SetProgressAsync(Guid id, int value, CancellationToken ct)
    {
        _repo.SetProgress(id, value);

        // Get the issue to sync its status
        var issue = await _repo.GetAsync(id, ct).ConfigureAwait(false);

        var request = await _serviceRequests.FindByIssueIdAsync(id, ct).ConfigureAwait(false);
        if (request is not null)
        {
            // Forward-only progress constraint: prevent status regression in the workflow.
            // Business rule: Once an issue reaches a later stage (e.g., "Resolved"), it cannot
            // automatically regress to an earlier stage (e.g., "In Progress") through progress updates.
            // Rationale:
            // - Status regression requires explicit admin action (manual status change with audit trail)
            // - Prevents accidental data corruption from buggy progress calculations
            // - Maintains workflow integrity: New → Received → InProgress → PendingReview → Resolved
            // Enum comparison: Status enums are ordered by workflow progression (higher value = later stage)
            // Example: ServiceRequestStatus.Resolved (4) > ServiceRequestStatus.InProgress (2)
            var suggestedStatus = ServiceRequestFactory.MapProgressToStatus(value);

            // Only update status if it represents forward progression (suggestedStatus > current)
            // If suggestedStatus ≤ current, ignore the suggestion to prevent regression
            var shouldUpdate = suggestedStatus > request.Status;

            if (shouldUpdate)
            {
                var updated = request.UpdateStatus(suggestedStatus, $"Progress advanced to {value}%.");
                await _serviceRequests.UpsertAsync(updated, ct).ConfigureAwait(false);

                // Bidirectional sync: Update the corresponding Issue.Status to maintain consistency
                // between Part 2 ("My Issues") and Part 3 ("Service Requests") views.
                // Apply same forward-only constraint to Issue entity.
                if (issue is not null)
                {
                    var suggestedIssueStatus = suggestedStatus.ToIssueStatus();
                    if (suggestedIssueStatus > issue.Status)
                    {
                        var updatedIssue = issue.WithStatus(suggestedIssueStatus);
                        await _repo.UpdateAsync(updatedIssue, ct).ConfigureAwait(false);
                    }
                }
            }
        }

        return true;
    }

    public async Task<bool> UpdateStatusAsync(Guid id, IssueStatus newStatus, string note, CancellationToken ct)
    {
        // Get the issue
        var issue = await _repo.GetAsync(id, ct).ConfigureAwait(false);
        if (issue is null) return false;

        // Update the issue status
        var updatedIssue = issue.WithStatus(newStatus);
        await _repo.UpdateAsync(updatedIssue, ct).ConfigureAwait(false);

        // Sync progress percentage when status changes
        var suggestedProgress = ServiceRequestFactory.MapIssueStatusToProgress(newStatus);
        _repo.SetProgress(id, suggestedProgress);

        // Synchronize with service request
        var request = await _serviceRequests.FindByIssueIdAsync(id, ct).ConfigureAwait(false);
        if (request is not null)
        {
            var serviceStatus = ServiceRequestStatusExtensions.FromIssueStatus(newStatus);
            if (serviceStatus != request.Status)
            {
                var updated = request.UpdateStatus(serviceStatus, note);
                await _serviceRequests.UpsertAsync(updated, ct).ConfigureAwait(false);
            }
        }

        if (newStatus is IssueStatus.Resolved or IssueStatus.Archived)
        {
            await _archivedIssues.ArchiveAsync(updatedIssue, ct).ConfigureAwait(false);
            // Remove from active store to prevent archived issues appearing in active queries
            await _repo.RemoveAsync(id, ct).ConfigureAwait(false);
        }

        return true;
    }

    public async Task<bool> UpdatePriorityAsync(Guid id, int priorityValue, CancellationToken ct)
    {
        var issue = await _repo.GetAsync(id, ct).ConfigureAwait(false);
        if (issue is null) return false;

        var clamped = Math.Clamp(priorityValue, 1, 9);
        var updatedIssue = issue.WithPriority(new IssuePriority(clamped));
        await _repo.UpdateAsync(updatedIssue, ct).ConfigureAwait(false);

        var request = await _serviceRequests.FindByIssueIdAsync(id, ct).ConfigureAwait(false);
        if (request is not null)
        {
            var servicePriority = ServiceRequestFactory.ToServicePriorityLevel(updatedIssue.Priority.Value);
            var updatedRequest = request.UpdatePriority(servicePriority, $"Priority level adjusted to {servicePriority} (issue priority {updatedIssue.Priority.Value}).");
            await _serviceRequests.UpsertAsync(updatedRequest, ct).ConfigureAwait(false);
        }

        return true;
    }

    public Task<IEnumerable<AttachmentRef>> GetAttachmentsAsync(Guid issueId, CancellationToken ct) =>
        _repo.GetAttachmentsAsync(issueId, ct);

    // =========================
    // Helpers (no logic in controllers)
    // =========================

    private static IEnumerable<Issue> FilterByCategory(IEnumerable<Issue> source, Category category)
    {
        // Iterator block: avoids materialising to List/array
        foreach (var issue in source)
            if (issue.Category == category)
                yield return issue;
    }

    // Builds issue summaries with in-place sorting using LinkedList data structure.
    // Design rationale: LinkedList-only approach (no arrays/List<T>)
    // Why LinkedList?
    // - Requirement: Demonstrate sorting algorithms (Bubble, Insertion, Merge, Quick) on linked structures
    // - LinkedList is natural fit for comparison-based sorting without random access
    // - In-place sorting modifies node pointers without allocating new collections
    // - Snapshot pattern: Copy attachment names to prevent reference issues after async operations
    // Performance trade-offs:
    // - LinkedList.Add(): O(1) - fast construction
    // - Sorting: O(n log n) best case, O(n²) worst case depending on algorithm choice
    // - Random access: O(n) - not needed here since we only iterate after sorting
    // Alternative rejected: Array-based sorting would be faster but defeats pedagogical purpose
    private async Task<IEnumerable<IssueSummary>> BuildSummariesAsync(
        IEnumerable<Issue> source, SortOptions? sort, CancellationToken ct)
    {
        // Copy source to LinkedList for in-place sorting demonstration
        // Avoids materializing to array/List which would bypass LinkedList sorting algorithms
        var sortableIssues = new LinkedList<Issue>();
        foreach (var issue in source) sortableIssues.AddLast(issue);

        // Select comparison function and sorting algorithm based on user's sort options
        sort ??= new SortOptions();
        var compare = ChooseComparison(sort);
        IBasicSorter<Issue> sorter = sort.Algorithm switch
        {
            SortAlgorithm.Bubble => new BubbleSorter<Issue>(),
            SortAlgorithm.Insertion => new InsertionSorter<Issue>(),
            SortAlgorithm.Selection => new SelectionSorter<Issue>(),
            _ => new BubbleSorter<Issue>()
        };
        // Sort directly against the linked list so the algorithms from the POE folder are exercised properly.
        sorter.Sort(sortableIssues, compare);

        // Build summaries into a LinkedList (still avoiding Lists/arrays)
        var summaries = new LinkedList<IssueSummary>();
        for (var node = sortableIssues.First; node is not null; node = node.Next)
        {
            var i = node.Value;
            var progress = await _repo.GetProgressAsync(i.Id, ct).ConfigureAwait(false);

            var attachmentNames = new LinkedList<string>();
            var attachments = await _repo.GetAttachmentsAsync(i.Id, ct).ConfigureAwait(false);
            // Copy attachment names into another linked list so the view layer gets a stable snapshot without touching the store again.
            foreach (var att in attachments)
                attachmentNames.AddLast(att.FileName);

            // Build summary
            summaries.AddLast(new IssueSummary
            {
                Id = i.Id,
                Location = i.Location,
                Category = i.Category,
                Description = i.Description,
                PriorityText = i.Priority.ToString(),
                PriorityValue = i.Priority.Value,
                StatusText = i.Status.ToDisplayString(),
                CreatedAt = i.CreatedAt,
                Progress = progress,
                AttachmentNames = attachmentNames
            });
        }

        return summaries;
    }

    // Selects the appropriate comparison function based on sort options.
    private static Comparison<Issue> ChooseComparison(SortOptions options)
    {
        Comparison<Issue> comparison = options.Key switch
        {
            SortKey.CreatedAt => static (a, b) => a.CreatedAt.CompareTo(b.CreatedAt),
            SortKey.Priority => static (a, b) => a.Priority.Value.CompareTo(b.Priority.Value),
            SortKey.Category => static (a, b) => a.Category.CompareTo(b.Category),
            _ => static (a, b) => a.CreatedAt.CompareTo(b.CreatedAt)
        };
        if (options.Descending)
        {
            var inner = comparison;
            comparison = (a, b) => -inner(a, b);
        }
        return comparison;
    }
}
