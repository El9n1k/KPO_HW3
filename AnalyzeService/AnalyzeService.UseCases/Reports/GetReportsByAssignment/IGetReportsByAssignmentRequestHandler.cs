namespace AnalyzeService.UseCases.Reports.GetReportsByAssignment;

public interface IGetReportsByAssignmentRequestHandler
{
    GetReportsByAssignmentResponse Handle(GetReportsByAssignmentRequest request);
}