using StoreService.Models;

namespace StoreService.UseCases.Artifacts.GetArtifactById;

public interface IGetArtifactByIdRepository
{
    Artifact? GetById(Guid id);
    byte[] ReadFile(string storagePath);
}