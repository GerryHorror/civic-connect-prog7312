using CivicConnect.Models.Contracts;
using CivicConnect.Models.Domain;

namespace CivicConnect.Services.Abstractions;

public interface IArchivedIssueService
{
    Task ArchiveAsync(Issue issue, CancellationToken ct);

    Task<IEnumerable<ArchivedIssueSnapshot>> SearchAsync(string? query, int take, CancellationToken ct);
}
