namespace StoreService.UseCases.Artifacts.AddArtifact;

public sealed record AddArtifactRequest(string FileName, string ContentType, byte[] Content);
