using CivicConnect.Models.Domain;

namespace CivicConnect.Services.Abstractions;

// Repository interface for managing issue reports. Includes methods for adding, retrieving, and updating issues, as well as managing attachments and processing progress.
public interface IIssueRepository
{
    Task AddAsync(Issue issue, CancellationToken ct);

    Task<bool> UpdateAsync(Issue issue, CancellationToken ct);

    Task<Issue?> GetAsync(Guid id, CancellationToken ct);

    Task<IEnumerable<Issue>> GetAllAsync(CancellationToken ct);

    Task<IEnumerable<Issue>> GetByCategoryAsync(Category category, CancellationToken ct);

    Task<bool> TryAttachAsync(Guid id, AttachmentRef attachment, CancellationToken ct);

    ValueTask<int> GetProgressAsync(Guid id, CancellationToken ct);

    Task<IEnumerable<AttachmentRef>> GetAttachmentsAsync(Guid issueId, CancellationToken ct);

    Task<IEnumerable<Issue>> GetByUserAsync(string userId, CancellationToken ct);

    void SetProgress(Guid id, int value);

    Task<bool> RemoveAsync(Guid id, CancellationToken ct);
}
