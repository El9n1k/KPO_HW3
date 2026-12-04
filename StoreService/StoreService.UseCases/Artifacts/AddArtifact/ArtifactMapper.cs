using StoreService.Models;

namespace StoreService.UseCases.Artifacts.AddArtifact;

internal static class ArtifactMapper
{
    public static Artifact ToEntity(this AddArtifactRequest request, Guid id, string storagePath) =>
        new Artifact(
            id,
            request.FileName,
            request.ContentType,
            request.Content.Length,
            storagePath,
            DateTime.UtcNow);

    public static AddArtifactResponse ToDto(this Artifact artifact) =>
        new AddArtifactResponse(
            artifact.Id,
            artifact.OriginalFileName,
            artifact.SizeBytes,
            artifact.UploadedAt);
}