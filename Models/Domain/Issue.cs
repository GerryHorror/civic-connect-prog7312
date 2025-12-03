namespace CivicConnect.Models.Domain;

// Core domain entity for a reported issue
// Attachments are stored externally in the in-memory store's maps.

public sealed class Issue
{
    public Guid Id { get;}
    public string Location { get; }
    public Category Category { get; }
    public string Description { get; }
    public IssuePriority Priority { get; }
    public IssueStatus Status { get; }
    public DateTimeOffset CreatedAt { get;}
    public string OwnerUserId { get;}

    public Issue(Guid id, string location, Category category, string description, IssuePriority priority,
        DateTimeOffset? createdAt = null, string ownerUserId = "", IssueStatus status = IssueStatus.New)
    {
        if (string.IsNullOrWhiteSpace(location)) throw new ArgumentException("Location is required", nameof(location));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required", nameof(description));

        Id = id;
        Location = location.Trim();
        Category = category;
        Description = description.Trim();
        Priority = priority;
        Status = status;
        CreatedAt = createdAt ?? DateTimeOffset.UtcNow;
        OwnerUserId = string.IsNullOrWhiteSpace(ownerUserId) ? throw new ArgumentException("OwnerUserId is required", nameof(ownerUserId)) : ownerUserId;
    }

    // Returns a new Issue with an updated priority
    public Issue WithPriority(IssuePriority newPriority) => new(Id, Location, Category, Description, newPriority, CreatedAt, OwnerUserId, Status);

    // Returns a new Issue with an updated status
    public Issue WithStatus(IssueStatus newStatus) => new(Id, Location, Category, Description, Priority, CreatedAt, OwnerUserId, newStatus);

    public override string ToString() => $"{Category} @ {Location} [{Priority}] ({Status.ToDisplayString()}) created by {OwnerUserId}";
}