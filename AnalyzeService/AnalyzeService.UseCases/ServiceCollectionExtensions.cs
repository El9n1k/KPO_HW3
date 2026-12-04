using AnalyzeService.UseCases.Reports.AnalyzeSubmission;
using AnalyzeService.UseCases.Reports.GetReportsByAssignment;
using AnalyzeService.UseCases.Reports.ListReports;
using Microsoft.Extensions.DependencyInjection;

namespace AnalyzeService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IAnalyzeSubmissionRequestHandler, AnalyzeSubmissionRequestHandler>();
        services.AddScoped<IGetReportsByAssignmentRequestHandler, GetReportsByAssignmentRequestHandler>();
        services.AddScoped<IListReportsRequestHandler, ListReportsRequestHandler>();

        return services;
    }
}