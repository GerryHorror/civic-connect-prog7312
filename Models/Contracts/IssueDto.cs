using CivicConnect.Models.Domain;

namespace CivicConnect.Models.Contracts;

// Data transfer object for reporting an issue
public sealed class IssueDto
{
    // Location of the issue (e.g., address or area)
    public string Location { get; init; } = string.Empty;

    // Category of the issue (e.g., Water, Electricity, etc.)
    public Category Category { get; init; }

    // Description of the issue
    public string Description { get; init; } = string.Empty;

    // Optional numeric priority (1..9). If null the service decides
    public int? Priority { get; init; }
}