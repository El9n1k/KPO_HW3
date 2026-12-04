namespace GatewayService.UseCases.Reports.GetReportsByAssignment;

public sealed record GetReportsByAssignmentResponse(
    string AssignmentId,
    List<GetReportsByAssignmentResponseItem> Reports);