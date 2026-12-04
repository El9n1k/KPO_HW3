namespace StoreService.UseCases.Artifacts.AddArtifact;

public sealed record AddArtifactResponse(Guid Id, string FileName, long SizeBytes, DateTime UploadedAt);