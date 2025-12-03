namespace CivicConnect.Models.ViewModels.Events;

// ViewModel for a single event card displaying event details
public sealed class EventCardVm
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Location { get; init; }
    public DateTimeOffset StartsAt { get; init; }
    public DateTimeOffset? EndsAt { get; init; }
    public string? ImagePath { get; init; }
    public string Category { get; init; } = "Community & Civic";
    public string SearchIndex { get; init; } = string.Empty;

    public bool HasImage => !string.IsNullOrWhiteSpace(ImagePath);
    public bool HasLocation => !string.IsNullOrWhiteSpace(Location);
    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);
}
