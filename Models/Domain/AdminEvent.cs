namespace CivicConnect.Models.Domain;

public sealed class AdminEvent
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset? EndsAt { get; set; }
    public string? ImagePath { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public bool IsUpcoming(DateTimeOffset reference) => StartsAt >= reference;
    public bool HasImage => !string.IsNullOrWhiteSpace(ImagePath);
}
