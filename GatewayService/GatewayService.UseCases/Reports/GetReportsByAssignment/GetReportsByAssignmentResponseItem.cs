namespace GatewayService.UseCases.Reports.GetReportsByAssignment;

public sealed record GetReportsByAssignmentResponseItem(
    Guid Id,
    string StudentName,
    Guid ArtifactId,
    DateTime SubmittedAt,
    string Status,
    bool IsSuccess,
    string Details);