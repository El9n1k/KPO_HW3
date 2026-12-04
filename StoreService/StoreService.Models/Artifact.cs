namespace StoreService.Models;

public sealed class Artifact
{
    public Guid Id { get; }
    public string OriginalFileName { get; }
    public string ContentType { get; }
    public long SizeBytes { get; }
    public string StoragePath { get; }
    public DateTime UploadedAt { get; }
    
    public Artifact(
        Guid id,
        string originalFileName,
        string contentType,
        long sizeBytes,
        string storagePath,
        DateTime uploadedAt)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Artifact ID cannot be empty", nameof(id));

        if (string.IsNullOrWhiteSpace(originalFileName))
            throw new ArgumentException("File name cannot be empty", nameof(originalFileName));

        if (string.IsNullOrWhiteSpace(contentType))
            throw new ArgumentException("Content type cannot be empty", nameof(contentType));

        if (sizeBytes < 0)
            throw new ArgumentException("File size cannot be negative", nameof(sizeBytes));

        if (string.IsNullOrWhiteSpace(storagePath))
            throw new ArgumentException("Storage path cannot be empty", nameof(storagePath));

        Id = id;
        OriginalFileName = originalFileName.Trim();
        ContentType = contentType.Trim();
        SizeBytes = sizeBytes;
        StoragePath = storagePath.Trim();
        UploadedAt = uploadedAt;
    }
}