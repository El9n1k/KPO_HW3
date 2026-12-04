using GatewayService.Infrastructure;
using GatewayService.Presentation.Endpoints;
using GatewayService.UseCases;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi("api");

var storeUrl = builder.Configuration["Services:StoreUrl"] ?? "http://localhost:5001";
var analyzeUrl = builder.Configuration["Services:AnalyzeUrl"] ?? "http://localhost:5002";
builder.Services.AddInfrastructure(storeUrl, analyzeUrl);

builder.Services.AddUseCases();

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/api.json", "GatewayService API");
});

app.MapSubmissionsEndpoints();
app.MapReportsEndpoints();

app.Run();