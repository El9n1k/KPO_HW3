using AnalyzeService.Models;

namespace AnalyzeService.UseCases.Reports.ListReports;

internal static class ListReportsMapper
{
    public static ListReportsResponseItem ToDto(this BuildReport report)
    {
        return new ListReportsResponseItem(
            report.Id,
            report.Assignment.Id,
            report.Submission.StudentName,
            report.Submission.ArtifactId,
            report.Submission.SubmittedAt,
            report.Status.ToString(),
            report.IsSuccess(),
            report.Details);
    }
}