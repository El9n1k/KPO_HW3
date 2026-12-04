using System.Net.Http.Json;
using GatewayService.UseCases.Clients;
using GatewayService.UseCases.Reports.GetReportsByAssignment;

namespace GatewayService.Infrastructure.Clients;

internal sealed class AnalyzeClient(HttpClient http) : IAnalyzeClient
{
    public AnalyzeResult Analyze(
        string studentName,
        string assignmentId,
        Guid artifactId,
        string fileName,
        long fileSize)
    {
        var body = new { studentName, assignmentId, artifactId, fileName, fileSize };
        var request = new HttpRequestMessage(HttpMethod.Post, "/reports") { Content = JsonContent.Create(body) };

        return ResponseReader.Read<AnalyzeResult>(http, request, "Analyze");
    }

    public GetReportsByAssignmentResponse GetReports(string assignmentId)
    {
        var url = $"/assignments/{Uri.EscapeDataString(assignmentId)}/reports";
        var request = new HttpRequestMessage(HttpMethod.Get, url);

        return ResponseReader.Read<GetReportsByAssignmentResponse>(http, request, "Analyze");
    }
}