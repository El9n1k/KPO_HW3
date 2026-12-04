using AnalyzeService.Infrastructure.Data;
using AnalyzeService.Infrastructure.Data.Reports;
using AnalyzeService.UseCases.Reports.AnalyzeSubmission;
using AnalyzeService.UseCases.Reports.GetReportsByAssignment;
using AnalyzeService.UseCases.Reports.ListReports;
using Microsoft.Extensions.DependencyInjection;

namespace AnalyzeService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string dataPath)
    {
        services.AddSingleton<IDataStorage>(new JsonStorage(dataPath));

        services.AddScoped<IAnalyzeSubmissionRepository, AnalyzeSubmissionRepository>();
        services.AddScoped<IGetReportsByAssignmentRepository, GetReportsByAssignmentRepository>();
        services.AddScoped<IListReportsRepository, ListReportsRepository>();

        return services;
    }
}