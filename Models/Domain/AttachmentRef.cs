namespace CivicConnect.Models.Domain;

// Lightweight reference to an uploaded file held in memory elsewhere
// No byte arrays stored here to respect the no arrays stipulation

public sealed class AttachmentRef : IEquatable<AttachmentRef>
{
    public Guid Id { get; }
    public string FileName { get; }
    public string ContentType { get; }
    public long SizeBytes { get; }
    public DateTimeOffset UploadedAt { get; }

    public AttachmentRef(Guid id, string fileName, string contentType, long sizeBytes, DateTimeOffset uploadedAt)
    {
        if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("File name is required", nameof(fileName));
        if (string.IsNullOrWhiteSpace(contentType)) throw new ArgumentException("Content type is required", nameof(contentType));
        if (sizeBytes < 0) throw new ArgumentOutOfRangeException(nameof(sizeBytes), "Size bytes must be greater than or equal to zero");
        
        Id = id;
        FileName = fileName;
        ContentType = contentType;
        SizeBytes = sizeBytes;
        UploadedAt = uploadedAt;
    }
    
    public bool Equals(AttachmentRef? other) => other is not null && Id.Equals(other.Id);
    public override bool Equals(object? obj) => obj is AttachmentRef other  && Equals(other);
    public override int GetHashCode() => Id.GetHashCode();

    public override string ToString() => $"{FileName} ({SizeBytes} bytes)";
}