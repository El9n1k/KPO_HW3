using GatewayService.UseCases.Reports.GetReportsByAssignment;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace GatewayService.Presentation.Endpoints;

public static class ReportsEndpoints
{
    public static IEndpointRouteBuilder MapReportsEndpoints(this IEndpointRouteBuilder app)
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
                catch (HttpRequestException ex)
                {
                    return Results.Problem(ex.Message, statusCode: 503);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithTags("Teacher")
            .WithName("GetReportsByAssignment")
            .WithSummary("Get reports by assignment")
            .WithDescription("Return build reports of all submissions for the assignment");

        app.MapGet("/assignments/{assignmentId}/reports/view", (
                string assignmentId,
                IGetReportsByAssignmentRequestHandler handler) =>
            {
                try
                {
                    var response = handler.Handle(new GetReportsByAssignmentRequest(assignmentId));
                    var html = ReportPage.Build(response);
                    return Results.Content(html, "text/html; charset=utf-8");
                }
                catch (HttpRequestException ex)
                {
                    return Results.Problem(ex.Message, statusCode: 503);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithTags("Teacher")
            .WithName("GetReportsPage")
            .WithSummary("Show reports page")
            .WithDescription("Return an HTML page with build report cards for the assignment");

        return app;
    }
}