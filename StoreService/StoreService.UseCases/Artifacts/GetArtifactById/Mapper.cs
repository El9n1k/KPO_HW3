using StoreService.Models;

namespace StoreService.UseCases.Artifacts.GetArtifactById;

internal static class Mapper
{
    public static GetArtifactByIdResponse ToDto(this Artifact artifact, byte[] content) =>
        new GetArtifactByIdResponse(
            content,
            artifact.OriginalFileName,
            artifact.ContentType);
}