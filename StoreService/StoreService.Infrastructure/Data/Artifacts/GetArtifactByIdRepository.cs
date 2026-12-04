using StoreService.Models;
using StoreService.UseCases.Artifacts.GetArtifactById;

namespace StoreService.Infrastructure.Data.Artifacts;

internal sealed class GetArtifactByIdRepository(IDataStorage storage) : IGetArtifactByIdRepository
{
    public Artifact? GetById(Guid id) =>
        storage.Load().Artifacts.FirstOrDefault(a => a.Id == id)?.ToDomain();

    public byte[] ReadFile(string storagePath) =>
        storage.ReadFile(storagePath);
}