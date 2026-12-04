namespace StoreService.UseCases.Artifacts.AddArtifact;

public interface IAddArtifactRequestHandler
{
    AddArtifactResponse Handle(AddArtifactRequest request);
}