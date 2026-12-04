using AnalyzeService.Models;

namespace AnalyzeService.UseCases.Reports.GetReportsByAssignment;

internal static class GetReportsByAssignmentMapper
{
    public static GetReportsByAssignmentResponseItem ToDto(this BuildReport report)
    {
        return new GetReportsByAssignmentResponseItem(
            report.Id,
            report.Submission.StudentName,
            report.Submission.ArtifactId,
            report.Submission.SubmittedAt,
            report.Status.ToString(),
            report.IsSuccess(),
            report.Details);
    }
}