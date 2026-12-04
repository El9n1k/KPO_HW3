using GatewayService.UseCases.Reports.GetReportsByAssignment;

namespace GatewayService.UseCases.Clients;

public interface IAnalyzeClient
{
    AnalyzeResult Analyze(
        string studentName,
        string assignmentId,
        Guid artifactId,
        string fileName,
        long fileSize);

    GetReportsByAssignmentResponse GetReports(string assignmentId);
}