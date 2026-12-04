namespace StoreService.UseCases.Artifacts.AddArtifact;

internal sealed class AddArtifactRequestHandler(IAddArtifactRepository repository) : IAddArtifactRequestHandler
{
    public AddArtifactResponse Handle(AddArtifactRequest request)
    {
        var id = Guid.NewGuid();
        var storagePath = repository.SaveFile(id, request.Content);

        var artifact = request.ToEntity(id, storagePath);

        repository.Add(artifact);

        return artifact.ToDto();
    }
}