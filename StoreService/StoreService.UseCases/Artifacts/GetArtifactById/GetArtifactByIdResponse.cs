namespace StoreService.UseCases.Artifacts.GetArtifactById;

public sealed record GetArtifactByIdResponse(byte[] Content, string FileName, string ContentType);