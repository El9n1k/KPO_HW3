using Microsoft.Extensions.DependencyInjection;
using StoreService.UseCases.Artifacts.AddArtifact;
using StoreService.UseCases.Artifacts.GetArtifactById;

namespace StoreService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IAddArtifactRequestHandler, AddArtifactRequestHandler>();
        services.AddScoped<IGetArtifactByIdRequestHandler, GetArtifactByIdRequestHandler>();

        return services;
    }
}