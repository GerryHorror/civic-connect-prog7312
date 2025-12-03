namespace CivicConnect.Models.ViewModels.Issues;

// ViewModel for a single row in the issue list. Includes ID, location, category, description, priority, creation date, progress, and attachments.
public sealed class IssueListRowVm
{
    public Guid Id { get; init; }
    public string Location { get; init; } = string.Empty;
    public string CategoryText { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string PriorityText { get; init; } = string.Empty;
    public int PriorityValue { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public int Progress { get; init; }  // 0..100
    public string StatusText { get; init; } = string.Empty;

    public IEnumerable<string> Attachments { get; init; } = Enumerable.Empty<string>();
}
