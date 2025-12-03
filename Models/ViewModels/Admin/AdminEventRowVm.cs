namespace CivicConnect.Models.ViewModels.Admin;

public sealed class AdminEventRowVm
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Location { get; init; }
    public string? ImagePath { get; init; }
    public string StartsAtText { get; init; } = string.Empty;
    public string? EndsAtText { get; init; }
    public string StatusBadge { get; init; } = "Scheduled";
    public bool IsUpcoming { get; init; }
}
