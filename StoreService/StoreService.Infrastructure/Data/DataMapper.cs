using Riok.Mapperly.Abstractions;
using StoreService.Infrastructure.Data.Dtos;
using StoreService.Models;

namespace StoreService.Infrastructure.Data;

[Mapper]
internal static partial class DataMapper
{
    public static partial ArtifactDto ToDto(this Artifact artifact);
    public static partial Artifact ToDomain(this ArtifactDto dto);
}