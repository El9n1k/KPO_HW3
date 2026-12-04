namespace StoreService.UseCases.Artifacts.GetArtifactById;

internal sealed class GetArtifactByIdRequestHandler(IGetArtifactByIdRepository repository) : IGetArtifactByIdRequestHandler
{
    public GetArtifactByIdResponse Handle(GetArtifactByIdRequest request)
    {
        var artifact = repository.GetById(request.Id)
                       ?? throw new ArgumentException($"Artifact with id {request.Id} was not found", nameof(request));

        var content = repository.ReadFile(artifact.StoragePath);

        return artifact.ToDto(content);
    }
}