using Microsoft.Extensions.DependencyInjection;
using StoreService.Infrastructure.Data;
using StoreService.Infrastructure.Data.Artifacts;
using StoreService.UseCases.Artifacts.AddArtifact;
using StoreService.UseCases.Artifacts.GetArtifactById;

namespace StoreService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string dataPath)
    {
        services.AddSingleton<IDataStorage>(new JsonStorage(dataPath));

        services.AddScoped<IAddArtifactRepository, AddArtifactRepository>();
        services.AddScoped<IGetArtifactByIdRepository, GetArtifactByIdRepository>();

        return services;
    }
}