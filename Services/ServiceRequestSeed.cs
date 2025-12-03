using System;
using System.Collections.Generic;
using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;

namespace CivicConnect.Services;

// Ensures every seeded issue has a matching service request so both citizen views stay in sync.
public static class ServiceRequestSeed
{
    public static async Task EnsureSeededAsync(
        IServiceRequestRepository repository,
        IIssueRepository issues,
        IUserRepository users,
        CancellationToken ct = default)
    {
        var userLookup = await BuildUserLookupAsync(users, ct).ConfigureAwait(false);
        var allIssues = await issues.GetAllAsync(ct).ConfigureAwait(false);

        foreach (var issue in allIssues)
        {
            var existing = await repository.FindByIssueIdAsync(issue.Id, ct).ConfigureAwait(false);
            if (existing is not null) continue;

            var progress = await issues.GetProgressAsync(issue.Id, ct).ConfigureAwait(false);
            var citizenName = userLookup.TryGetValue(issue.OwnerUserId, out var name) ? name : "Citizen";
            var request = ServiceRequestFactory.FromIssue(issue, citizenName, progress);

            await repository.UpsertAsync(request, ct).ConfigureAwait(false);
        }
    }

    private static async Task<Dictionary<string, string>> BuildUserLookupAsync(IUserRepository users, CancellationToken ct)
    {
        var lookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var allUsers = await users.GetAllAsync(ct).ConfigureAwait(false);
        foreach (var user in allUsers)
        {
            lookup[user.Id] = user.UserName;
        }

        return lookup;
    }
}
