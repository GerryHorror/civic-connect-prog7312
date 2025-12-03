using CivicConnect.Models.Domain;

namespace CivicConnect.Models.Contracts;

// Summary info for a reported issue, used for listing and display
public sealed class IssueSummary : IComparable<IssueSummary>
{
    // Unique identifier for the issue
    public Guid Id { get; init; }

    // Location of the issue
    public string Location { get; init; } = string.Empty;

    // Category of the issue (e.g., Water, Electricity, etc.)
    public Category Category { get; init; }

    // Description of the issue
    public string Description { get; init; } = string.Empty;

    // Priority as display text (e.g., "High", "Low")
    public string PriorityText { get; init; } = string.Empty;

    // Status as display text (e.g., "New", "In Progress", "Pending Review)
    public string StatusText { get; init; } = string.Empty;

    // When the issue was created
    public DateTimeOffset CreatedAt { get; init; }

    // Progress value (0..100)
    public int Progress { get; init; } // 0..100

    // Numeric priority value (1-9) used for AVL + admin editing
    public int PriorityValue { get; init; }

    // List of attachment file names
    public IEnumerable<string> AttachmentNames { get; init; } = Enumerable.Empty<string>();

    public int CompareTo(IssueSummary? other)
    {
        if (ReferenceEquals(this, other)) return 0;
        if (other is null) return 1;

        var createdComparison = CreatedAt.CompareTo(other.CreatedAt);
        if (createdComparison != 0)
        {
            return createdComparison;
        }

        return Id.CompareTo(other.Id);
    }
}
