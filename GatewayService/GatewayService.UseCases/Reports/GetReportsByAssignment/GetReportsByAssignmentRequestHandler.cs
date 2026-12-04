using GatewayService.UseCases.Clients;

namespace GatewayService.UseCases.Reports.GetReportsByAssignment;

internal sealed class GetReportsByAssignmentRequestHandler(IAnalyzeClient analyzeClient)
    : IGetReportsByAssignmentRequestHandler
{
    public GetReportsByAssignmentResponse Handle(GetReportsByAssignmentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.AssignmentId))
        {
            throw new ArgumentException("Assignment id is required");
        }

        return analyzeClient.GetReports(request.AssignmentId);
    }
}