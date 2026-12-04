using AnalyzeService.UseCases.Reports.AnalyzeSubmission;
using AnalyzeService.UseCases.Reports.GetReportsByAssignment;
using AnalyzeService.UseCases.Reports.ListReports;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AnalyzeService.Presentation;

public static class ReportsEndpoints
{
    public static IEndpointRouteBuilder MapReportsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapAnalyzeSubmission()
            .MapGetReportsByAssignment()
            .MapListReports();

        return app;
    }

    private static IEndpointRouteBuilder MapAnalyzeSubmission(this IEndpointRouteBuilder app)
    {
        app.MapPost("/reports", (
            AnalyzeSubmissionRequest request,
            IAnalyzeSubmissionRequestHandler handler) =>
        {
            try
            {
                var response = handler.Handle(request);
                return Results.Ok(response);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithTags("Reports")
        .WithName("AnalyzeSubmission")
        .WithSummary("Analyze a submission")
        .WithDescription("Check the submitted file and save the build report");

        return app;
    }

    private static IEndpointRouteBuilder MapGetReportsByAssignment(this IEndpointRouteBuilder app)
    {
        app.MapGet("/assignments/{assignmentId}/reports", (
            string assignmentId,
            IGetReportsByAssignmentRequestHandler handler) =>
        {
            try
            {
                var response = handler.Handle(new GetReportsByAssignmentRequest(assignmentId));
                return Results.Ok(response);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithTags("Reports")
        .WithName("GetReportsByAssignment")
        .WithSummary("Get reports by assignment")
        .WithDescription("Return build reports of all submissions for the assignment");

        return app;
    }

    private static IEndpointRouteBuilder MapListReports(this IEndpointRouteBuilder app)
    {
        app.MapGet("/reports", (IListReportsRequestHandler handler) =>
        {
            var response = handler.Handle();
            return Results.Ok(response);
        })
        .WithTags("Reports")
        .WithName("ListReports")
        .WithSummary("List all reports")
        .WithDescription("Return all saved build reports");

        return app;
    }
}