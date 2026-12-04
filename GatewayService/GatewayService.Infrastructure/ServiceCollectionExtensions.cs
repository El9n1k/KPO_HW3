using GatewayService.Infrastructure.Clients;
using GatewayService.UseCases.Clients;
using Microsoft.Extensions.DependencyInjection;

namespace GatewayService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string storeUrl,
        string analyzeUrl)
    {
        services.AddHttpClient<IStoreClient, StoreClient>(client =>
        {
            client.BaseAddress = new Uri(storeUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddHttpClient<IAnalyzeClient, AnalyzeClient>(client =>
        {
            client.BaseAddress = new Uri(analyzeUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}