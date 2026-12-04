namespace AnalyzeService.Infrastructure.Data.Dtos;

public sealed record BuildReportDto(
    Guid Id,
    string StudentName,
    string AssignmentId,
    Guid ArtifactId,
    DateTime SubmittedAt,
    bool IsSuccess,
    string Details,
    DateTime CreatedAt);