namespace StoreService.UseCases.Artifacts.GetArtifactById;

public interface IGetArtifactByIdRequestHandler
{
    GetArtifactByIdResponse Handle(GetArtifactByIdRequest request);
}