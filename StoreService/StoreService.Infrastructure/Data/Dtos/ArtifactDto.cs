namespace StoreService.Infrastructure.Data.Dtos;

public sealed record ArtifactDto(
    Guid Id,
    string OriginalFileName,
    string ContentType,
    long SizeBytes,
    string StoragePath,
    DateTime UploadedAt);