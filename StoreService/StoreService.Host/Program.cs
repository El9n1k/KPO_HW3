using StoreService.Infrastructure;
using StoreService.Presentation.Endpoints;
using StoreService.UseCases;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi("api");

var dataPath = builder.Configuration["Storage:DataPath"] ?? "data";
builder.Services.AddInfrastructure(dataPath);

builder.Services.AddUseCases();

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/api.json", "StoreService API");
});

app.MapArtifactsEndpoints();

app.Run();