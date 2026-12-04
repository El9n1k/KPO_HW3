using GatewayService.UseCases.Reports.GetReportsByAssignment;
using GatewayService.UseCases.Submissions.SubmitWork;
using Microsoft.Extensions.DependencyInjection;

namespace GatewayService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ISubmitWorkRequestHandler, SubmitWorkRequestHandler>();
        services.AddScoped<IGetReportsByAssignmentRequestHandler, GetReportsByAssignmentRequestHandler>();

        return services;
    }
}