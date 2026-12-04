using AnalyzeService.Infrastructure.Data.Dtos;
using AnalyzeService.Models;

namespace AnalyzeService.Infrastructure.Data;

internal static class DataMapper
{
    public static BuildReportDto ToDto(this BuildReport report)
    {
        return new BuildReportDto(
            report.Id,
            report.Submission.StudentName,
            report.Assignment.Id,
            report.Submission.ArtifactId,
            report.Submission.SubmittedAt,
            report.IsSuccess(),
            report.Details,
            report.CreatedAt);
    }

    public static BuildReport ToEntity(this BuildReportDto dto)
    {
        var assignment = new Assignment(dto.AssignmentId);
        var submission = new Submission(
            dto.StudentName,
            dto.ArtifactId,
            dto.SubmittedAt);
        var status = dto.IsSuccess ? BuildStatus.Success : BuildStatus.Failed;

        return new BuildReport(
            dto.Id,
            assignment,
            submission,
            status,
            dto.Details,
            dto.CreatedAt);
    }
}