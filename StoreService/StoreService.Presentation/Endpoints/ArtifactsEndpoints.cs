using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using StoreService.UseCases.Artifacts.AddArtifact;
using StoreService.UseCases.Artifacts.GetArtifactById;

namespace StoreService.Presentation.Endpoints;

public static class ArtifactsEndpoints
{
    public static WebApplication MapArtifactsEndpoints(this WebApplication app)
    {
        app.MapGroup("/artifacts")
            .WithTags("Artifacts")
            .MapAddArtifact()
            .MapGetArtifactById();

        return app;
    }

    private static RouteGroupBuilder MapAddArtifact(this RouteGroupBuilder group)
    {
        group.MapPost("", (IFormFile? file, IAddArtifactRequestHandler handler) =>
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

            var request = new AddArtifactRequest(file.FileName, contentType, memory.ToArray());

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
        .DisableAntiforgery()
        .WithName("AddArtifact")
        .WithSummary("Upload an artifact")
        .WithDescription("Save a file and return its id");

        return group;
    }

    private static RouteGroupBuilder MapGetArtifactById(this RouteGroupBuilder group)
    {
        group.MapGet("{id:guid}", (Guid id, IGetArtifactByIdRequestHandler handler) =>
        {
            try
            {
                var response = handler.Handle(new GetArtifactByIdRequest(id));
                return Results.File(response.Content, response.ContentType, response.FileName);
            }
            catch (ArgumentException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
        })
        .WithName("GetArtifactById")
        .WithSummary("Download an artifact")
        .WithDescription("Get a saved file by its id");

        return group;
    }
}