namespace AnalyzeService.UseCases.Reports.ListReports;

public sealed record ListReportsResponseItem(
    Guid Id,
    string AssignmentId,
    string StudentName,
    Guid ArtifactId,
    DateTime SubmittedAt,
    string Status,
    bool IsSuccess,
    string Details);