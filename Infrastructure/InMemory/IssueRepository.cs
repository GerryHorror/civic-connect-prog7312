using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;

namespace CivicConnect.Infrastructure.InMemory;

public sealed class IssueRepository : IIssueRepository
{
    private readonly IssueMemoryStore _store;

    public IssueRepository(IssueMemoryStore store) => _store = store;

    public Task AddAsync(Issue issue, CancellationToken ct)
    {
        _store.Add(issue);
        _store.EnqueueForProcessing(issue.Id);
        return Task.CompletedTask;
    }

    // Updates an existing issue
    public Task<bool> UpdateAsync(Issue issue, CancellationToken ct)
    {
        var updated = _store.Update(issue);
        return Task.FromResult(updated);
    }

    // Gets a specific issue by id
    public Task<Issue?> GetAsync(Guid id, CancellationToken ct)
    {
        _store.TryGet(id, out var issue);
        return Task.FromResult(issue);
    }

    // Gets all issues in the store
    public Task<IEnumerable<Issue>> GetAllAsync(CancellationToken ct) =>
        Task.FromResult(_store.EnumerateAll());

    // Gets all issues for a specific category
    public Task<IEnumerable<Issue>> GetByCategoryAsync(Category category, CancellationToken ct) =>
        Task.FromResult(_store.EnumerateByCategory(category));

    // Attaches a file reference to an issue
    public Task<bool> TryAttachAsync(Guid id, AttachmentRef attachment, CancellationToken ct) =>
        Task.FromResult(_store.TryAttach(id, attachment));

    // Gets the progress value (0-100) for an issue
    public ValueTask<int> GetProgressAsync(Guid id, CancellationToken ct)
    {
        _ = _store.TryGetProgress(id, out var p);
        return ValueTask.FromResult(p);
    }

    // Gets all attachments for a specific issue
    public Task<IEnumerable<AttachmentRef>> GetAttachmentsAsync(Guid issueId, CancellationToken ct) =>
        Task.FromResult(_store.EnumerateAttachments(issueId));

    // Gets all issues reported by a specific user
    public Task<IEnumerable<Issue>> GetByUserAsync(string userId, CancellationToken ct) =>
        Task.FromResult(_store.EnumerateByUser(userId));

    public void SetProgress(Guid id, int value) => _store.SetProgress(id, value);

    public Task<bool> RemoveAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(_store.Remove(id));
}
