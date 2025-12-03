namespace CivicConnect.Models.ViewModels.Home;

// ViewModel for a single event card on the home page
public sealed class HomeEventCardVm
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Location { get; init; }
    public DateTimeOffset StartsAt { get; init; }
    public DateTimeOffset? EndsAt { get; init; }
    public string? ImagePath { get; init; }

    public bool HasImage => !string.IsNullOrWhiteSpace(ImagePath);
    public bool HasLocation => !string.IsNullOrWhiteSpace(Location);
}
