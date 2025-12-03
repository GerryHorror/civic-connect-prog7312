using CivicConnect.Models.Domain;

namespace CivicConnect.Models.Contracts;

// Snapshot stored in the AVL-based archive for resolved issues
public sealed record ArchivedIssueSnapshot(
    Guid Id,
    string Location,
    string CategoryText,
    string Description,
    DateTimeOffset ResolvedAt) : IComparable<ArchivedIssueSnapshot>
{
    public int CompareTo(ArchivedIssueSnapshot? other)
    {
        if (ReferenceEquals(this, other)) return 0;
        if (other is null) return 1;

        var resolvedComparison = ResolvedAt.CompareTo(other.ResolvedAt);
        if (resolvedComparison != 0)
        {
            return resolvedComparison;
        }

        return Id.CompareTo(other.Id);
    }
}
