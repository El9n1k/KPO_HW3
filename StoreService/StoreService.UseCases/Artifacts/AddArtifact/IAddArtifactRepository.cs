using StoreService.Models;

namespace StoreService.UseCases.Artifacts.AddArtifact;

public interface IAddArtifactRepository
{
    string SaveFile(Guid id, byte[] content);
    void Add(Artifact artifact);
}