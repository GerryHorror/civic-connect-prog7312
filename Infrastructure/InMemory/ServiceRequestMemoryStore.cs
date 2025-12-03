using CivicConnect.Models.Domain;

namespace CivicConnect.Infrastructure.InMemory;

// Thread-safe in-memory store for service requests leveraging tree/heap snapshots.
public sealed class ServiceRequestMemoryStore
{
    private readonly object _sync = new();
    private readonly Dictionary<Guid, ServiceRequest> _requests = new();
    private readonly Dictionary<Guid, Guid> _requestIdByIssueId = new();

    public void Upsert(ServiceRequest request)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));
        lock (_sync)
        {
            // Check if this RequestId already exists with a different IssueId mapping
            if (_requests.TryGetValue(request.RequestId, out var existing))
            {
                // Clean up old IssueId mapping if it changed
                if (existing.IssueId is Guid oldIssueId && oldIssueId != request.IssueId)
                {
                    _requestIdByIssueId.Remove(oldIssueId);
                }
            }

            _requests[request.RequestId] = request;
            if (request.IssueId is Guid issueId)
            {
                _requestIdByIssueId[issueId] = request.RequestId;
            }
        }
    }

    public bool TryGet(Guid id, out ServiceRequest? request)
    {
        lock (_sync)
        {
            return _requests.TryGetValue(id, out request);
        }
    }

    public IReadOnlyCollection<ServiceRequest> SnapshotAll()
    {
        lock (_sync)
        {
            return _requests.Values.ToArray();
        }
    }

    public IReadOnlyCollection<ServiceRequest> SnapshotByCitizen(string citizenName)
    {
        lock (_sync)
        {
            return _requests.Values
                .Where(r => string.Equals(r.CitizenName, citizenName, StringComparison.OrdinalIgnoreCase))
                .ToArray();
        }
    }

    public bool TryGetByIssueId(Guid issueId, out ServiceRequest? request)
    {
        lock (_sync)
        {
            if (_requestIdByIssueId.TryGetValue(issueId, out var requestId) &&
                _requests.TryGetValue(requestId, out var match))
            {
                request = match;
                return true;
            }
        }

        request = null;
        return false;
    }
}
