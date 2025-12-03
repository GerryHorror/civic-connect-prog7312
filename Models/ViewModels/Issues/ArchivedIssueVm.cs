namespace CivicConnect.Models.ViewModels.Issues;

public sealed class ArchivedIssueVm
{
    public Guid Id { get; init; }

    public string Location { get; init; } = string.Empty;

    public string CategoryText { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public DateTimeOffset ResolvedAt { get; init; }

    public string Summary => $"{CategoryText} @ {Location}";
}
