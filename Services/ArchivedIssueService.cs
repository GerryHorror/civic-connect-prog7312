using System;
using System.Collections.Generic;
using System.Linq;
using CivicConnect.Algorithms.Trees;
using CivicConnect.Models.Contracts;
using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;

namespace CivicConnect.Services;

// Maintains an AVL-backed archive of resolved issues for balanced retrievals
public sealed class ArchivedIssueService : IArchivedIssueService
{
    private readonly AvlTree<ArchivedIssueSnapshot> _tree = new();
    private readonly HashSet<Guid> _archivedIds = new();
    private readonly object _sync = new();

    public Task ArchiveAsync(Issue issue, CancellationToken ct)
    {
        if (issue is null) throw new ArgumentNullException(nameof(issue));
        if (issue.Status is not IssueStatus.Resolved and not IssueStatus.Archived)
        {
            return Task.CompletedTask;
        }

        var snapshot = new ArchivedIssueSnapshot(
            issue.Id,
            issue.Location,
            issue.Category.ToString(),
            issue.Description,
            DateTimeOffset.UtcNow);

        lock (_sync)
        {
            if (_archivedIds.Add(issue.Id))
            {
                _tree.Insert(snapshot);
            }
        }

        return Task.CompletedTask;
    }

    public Task<IEnumerable<ArchivedIssueSnapshot>> SearchAsync(string? query, int take, CancellationToken ct)
    {
        IEnumerable<ArchivedIssueSnapshot> ordered;
        lock (_sync)
        {
            ordered = _tree.InOrderTraversal().ToList();
        }

        ordered = ordered.Reverse();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var needle = query.Trim();
            ordered = ordered.Where(s =>
                s.Location.Contains(needle, StringComparison.OrdinalIgnoreCase) ||
                s.Description.Contains(needle, StringComparison.OrdinalIgnoreCase) ||
                s.CategoryText.Contains(needle, StringComparison.OrdinalIgnoreCase));
        }

        var results = ordered.Take(Math.Max(5, take)).ToList();
        return Task.FromResult<IEnumerable<ArchivedIssueSnapshot>>(results);
    }
}
