using CivicConnect.Models.Domain;

namespace CivicConnect.Infrastructure.InMemory;

// Canonical in-memory store for issues and related indexes
// Storage uses the following data structures: LinkedList, Dictionary, SortedDictionary, HashSet, Queue
// Thread safety is provided via a private lock

public sealed class IssueMemoryStore
{
    private readonly object _sync = new();

    private readonly SemaphoreSlim _pendingSignal = new(initialCount: 0, maxCount: int.MaxValue);

    // Canonical chronological storage
    private readonly LinkedList<Issue> _issues = new();

    // 0(1) lookup and removal by id (points to the node _issues)
    private readonly Dictionary<Guid, LinkedListNode<Issue>> _byId = new();

    // Category - set of issue ids for fast filtering 
    private readonly SortedDictionary<Category, HashSet<Guid>> _byCategory = new();

    // Issue id - set of attachments 
    private readonly Dictionary<Guid, HashSet<AttachmentRef>> _attachments = new();

    // Background processing queue and progress map
    private readonly Queue<Guid> _pending = new();
    private readonly Dictionary<Guid, int> _progress = new(); // 0..100

    private readonly Dictionary<string, HashSet<Guid>> _byUser = new();

    public int Count
    {
        get
        {
            lock (_sync) return _issues.Count;
        }
    }

    // Adds a new issue to the chronological list and updates all secondary indexes for fast lookup.
    // Multi-index synchronisation requirements:
    // 1. _issues (LinkedList): Maintains chronological insertion order (primary storage)
    // 2. _byId (Dictionary): Enables O(1) lookup by issue ID
    // 3. _byUser (Dictionary): Groups issues by owner for "My Issues" queries
    // 4. _byCategory (Dictionary): Groups issues by category for filtering/search
    // 5. _attachments (Dictionary): Tracks file attachments per issue
    // 6. _progress (Dictionary): Stores resolution progress percentage (0-100)
    //
    // All indexes must be updated atomically within the lock to maintain consistency.
    // If any index update is missed, subsequent queries will return incomplete or incorrect results.
    // Thread-safety: lock (_sync) ensures no concurrent modifications corrupt index state.
    public void Add(Issue issue)
    {
        if (issue is null) throw new ArgumentNullException(nameof(issue));
        lock (_sync)
        {
            if (_byId.ContainsKey(issue.Id))
                throw new InvalidOperationException($"Issue with id {issue.Id} already exists.");

            // Add to primary chronological storage and create ID index entry
            var node = _issues.AddLast(issue);
            _byId[issue.Id] = node;

            // Update user index: create set if first issue for this user, then add issue ID
            if (!_byUser.TryGetValue(issue.OwnerUserId, out var userIssueIds))
            {
                userIssueIds = new HashSet<Guid>();
                _byUser[issue.OwnerUserId] = userIssueIds;
            }

            userIssueIds.Add(issue.Id);

            // Update category index: create set if first issue in this category, then add issue ID
            if (!_byCategory.TryGetValue(issue.Category, out var categorySet))
            {
                categorySet = new HashSet<Guid>();
                _byCategory[issue.Category] = categorySet;
            }
            categorySet.Add(issue.Id);

            // Initialise empty attachment set for this issue
            if (!_attachments.ContainsKey(issue.Id))
                _attachments[issue.Id] = new HashSet<AttachmentRef>();

            // Initialise progress to 0% (new issue has no work done)
            _progress[issue.Id] = 0;
        }
    }

    // Update an existing issue while preserving its position in the chronological list
    public bool Update(Issue issue)
    {
        if (issue is null) throw new ArgumentNullException(nameof(issue));
        lock (_sync)
        {
            if (!_byId.TryGetValue(issue.Id, out var node)) return false;

            var oldIssue = node.Value;

            // Update the node value in place
            node.Value = issue;

            // Update category index if category changed.
            // Index structure choice: HashSet<Guid> instead of List<Guid>
            // Rationale:
            // - HashSet.Add() is O(1) average, List.Add() is O(1) amortised but requires Contains() check
            // - HashSet.Remove() is O(1) average, List.Remove() is O(n)
            // - Category filtering queries need membership testing: "give me all issues in category X"
            // - HashSet prevents duplicate IDs naturally (set semantics)
            // - Trade-off: HashSet uses more memory (~3x overhead) but queries are faster
            // Performance: For typical usage (10-1000 issues per category), HashSet is optimal.
            if (oldIssue.Category != issue.Category)
            {
                // Remove from old category index
                if (_byCategory.TryGetValue(oldIssue.Category, out var oldCategorySet))
                {
                    oldCategorySet.Remove(issue.Id);
                    // Clean up empty category entries to avoid memory leaks
                    if (oldCategorySet.Count == 0)
                        _byCategory.Remove(oldIssue.Category);
                }

                // Add to new category index
                if (!_byCategory.TryGetValue(issue.Category, out var newCategorySet))
                {
                    newCategorySet = new HashSet<Guid>();
                    _byCategory[issue.Category] = newCategorySet;
                }
                newCategorySet.Add(issue.Id);
            }

            // Note: OwnerUserId should not change, but if it does, the index would need updating
            // For now, we assume OwnerUserId is immutable

            return true;
        }
    }

    // Remove an issue and all of its index entries
    public bool Remove(Guid id)
    {
        lock (_sync)
        {
            if (!_byId.TryGetValue(id, out var node)) return false;

            // Remove from linked list
            _issues.Remove(node);
            _byId.Remove(id);

            // Remove from category index
            var issue = node.Value;
            var owner = issue.OwnerUserId;
            if (_byUser.TryGetValue(owner, out var userIssueIds))
            {
                userIssueIds.Remove(id);
                if (userIssueIds.Count == 0) _byUser.Remove(owner);
            }

            if (_byCategory.TryGetValue(issue.Category, out var categorySet))
            {
                categorySet.Remove(id);
                if (categorySet.Count == 0)
                    _byCategory.Remove(issue.Category);
            }

            // Remove attachments and progress
            _attachments.Remove(id);
            _progress.Remove(id);

            // If queued it may still be in _pending; the queue itself is not scanned here.
            return true;
        }
    }

    // Try get a specific issue by id
    public bool TryGet(Guid id, out Issue? issue)
    {
        lock (_sync)
        {
            if (_byId.TryGetValue(id, out var node))
            {
                issue = node.Value;
                return true;
            }
        }

        issue = null;
        return false;
    }

    // Attach a file reference to an existing issue
    public bool TryAttach(Guid id, AttachmentRef attachment)
    {
        if (attachment is null) throw new ArgumentNullException(nameof(attachment));
        lock (_sync)
        {
            if (!_byId.ContainsKey(id)) return false;
            if (!_attachments.TryGetValue(id, out var set))
            {
                set = new HashSet<AttachmentRef>();
                _attachments[id] = set;
            }

            return set.Add(attachment);
        }
    }

    // Enumerate all issues in chronological order. Holds the lock during enumeration
    public IEnumerable<Issue> EnumerateAll()
    {
        lock (_sync)
        {
            for (var node = _issues.First; node is not null; node = node.Next)
                yield return node.Value;
        }
    }

    // Enumerate issues for a given category in insertion order
    public IEnumerable<Issue> EnumerateByCategory(Category category)
    {
        lock (_sync)
        {
            if (!_byCategory.TryGetValue(category, out var set)) yield break;
            foreach (var id in set)
            {
                // _byId must contain the id if indexes are consistent
                if (_byId.TryGetValue(id, out var node))
                    yield return node.Value;
            }
        }
    }

    // Get the attachments linked to an issue id
    public IEnumerable<AttachmentRef> EnumerateAttachments(Guid id)
    {
        lock (_sync)
        {
            if (_attachments.TryGetValue(id, out var set))
            {
                foreach (var a in set) yield return a;
            }
        }
    }

    // Create a detached LinkedList snapshot of all issues (useful for sorting without exposing internal nodes)
    public LinkedList<Issue> SnapshotLinkedList()
    {
        var copy = new LinkedList<Issue>();
        lock (_sync)
        {
            for (var node = _issues.First; node is not null; node = node.Next)
                copy.AddLast(node.Value);
        }

        return copy;
    }

    // Background processing primitives
    public Task WaitForWorkAsync(CancellationToken ct) => _pendingSignal.WaitAsync(ct);

    // Enqueue an issue for background processing
    public void EnqueueForProcessing(Guid id)
    {
        lock (_sync)
        {
            if (_byId.ContainsKey(id))
                _pending.Enqueue(id);
            else
                return;
        }

        _pendingSignal.Release();
    }

    // Try take an item from the queue. Return false if none are pending 
    public bool TryDequeue(out Guid id)
    {
        lock (_sync)
        {
            if (_pending.Count > 0)
            {
                id = _pending.Dequeue();
                return true;
            }
        }

        id = default;
        return false;
    }

    // Update progress for an issue id. Value is clamped to 0..100
    public void SetProgress(Guid id, int value)
    {
        if (value < 0) value = 0;
        if (value > 100) value = 100;
        lock (_sync)
        {
            if (_byId.ContainsKey(id))
                _progress[id] = value;
        }
    }

    // Try to get current progress for an issue id. Returns 0 if unknown
    public bool TryGetProgress(Guid id, out int progress)
    {
        lock (_sync)
        {
            if (_progress.TryGetValue(id, out var p))
            {
                progress = p;
                return true;
            }
        }

        progress = 0;
        return false;
    }
    
    public IEnumerable<Issue> EnumerateByUser(string userId)
    {
        lock (_sync)
        {
            if (!_byUser.TryGetValue(userId, out var userIssueIds)) yield break;
            foreach (var id in userIssueIds)
            {
                if (_byId.TryGetValue(id, out var node))
                    yield return node.Value;
            }
        }
    }
}
