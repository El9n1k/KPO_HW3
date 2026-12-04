using GatewayService.UseCases.Submissions.SubmitWork;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace GatewayService.Presentation.Endpoints;

public static class SubmissionsEndpoints
{
    public static IEndpointRouteBuilder MapSubmissionsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/submissions", (
                [FromForm] string? studentName,
                [FromForm] string? assignmentId,
                IFormFile? file,
                ISubmitWorkRequestHandler handler) =>
            {
                if (file is null || string.IsNullOrWhiteSpace(file.FileName))
                {
                    return Results.BadRequest(new { error = "File with a name is required" });
                }

                using var memory = new MemoryStream();
                file.CopyTo(memory);

                var contentType = string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType;

                var request = new SubmitWorkRequest(
                    studentName ?? "",
                    assignmentId ?? "",
                    file.FileName,
                    contentType,
                    memory.ToArray());

                try
                {
                    var response = handler.Handle(request);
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
            .DisableAntiforgery()
            .WithTags("Student")
            .WithName("SubmitWork")
            .WithSummary("Submit homework")
            .WithDescription("Save the file in Store, then check it in Analyze and return the result");

        return app;
    }
}