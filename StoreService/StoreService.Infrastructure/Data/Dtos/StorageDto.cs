namespace StoreService.Infrastructure.Data.Dtos;

internal sealed class StorageDto
{
    public List<ArtifactDto> Artifacts { get; set; } = new();
}