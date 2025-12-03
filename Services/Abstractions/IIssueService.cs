using CivicConnect.Models.Contracts;
using CivicConnect.Models.Domain;

namespace CivicConnect.Services.Abstractions;

// Service interface for managing issue reports. Includes methods for submitting issues, attaching files, listing issues with optional filtering and sorting, retrieving individual issues, and tracking processing progress.
public interface IIssueService
{
    Task<Guid> SubmitAsync(IssueDto dto, string ownerUserId, CancellationToken ct);

    Task AttachFileAsync(Guid issueId, string fileName, string contentType, long sizeBytes, Stream content, CancellationToken ct);

    Task<IEnumerable<IssueSummary>> ListAsync(Category? categoryFilter, SortOptions? sort, CancellationToken ct);

    ValueTask<int> GetProgressAsync(Guid id, CancellationToken ct);

    Task<Issue?> GetAsync(Guid id, CancellationToken ct);

    Task<IEnumerable<IssueSummary>> ListForUserAsync(string ownerUserId, Category? category, SortOptions? sort, CancellationToken ct);

    Task<IEnumerable<IssueSummary>> ListAllAsync(Category? category, SortOptions? sort, CancellationToken ct);

    Task<bool> SetProgressAsync(Guid id, int value, CancellationToken ct); // Admin-only usage

    Task<bool> UpdateStatusAsync(Guid id, IssueStatus newStatus, string note, CancellationToken ct); // Admin-only usage

    Task<bool> UpdatePriorityAsync(Guid id, int priorityValue, CancellationToken ct); // Admin-only usage

    Task<IEnumerable<AttachmentRef>> GetAttachmentsAsync(Guid issueId, CancellationToken ct);
}
