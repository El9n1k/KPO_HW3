using StoreService.Infrastructure.Data.Dtos;
using StoreService.Models;
using StoreService.UseCases.Artifacts.AddArtifact;

namespace StoreService.Infrastructure.Data.Artifacts;

internal sealed class AddArtifactRepository(IDataStorage storage) : IAddArtifactRepository
{
    private static readonly object locker = new();

    public string SaveFile(Guid id, byte[] content) =>
        storage.SaveFile(id, content);

    public void Add(Artifact artifact)
    {
        lock (locker)
        {
            StorageDto database = storage.Load();
            database.Artifacts.Add(artifact.ToDto());
            storage.Save(database);
        }
    }
}