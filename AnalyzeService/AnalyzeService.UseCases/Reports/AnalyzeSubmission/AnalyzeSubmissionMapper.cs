using AnalyzeService.Models;

namespace AnalyzeService.UseCases.Reports.AnalyzeSubmission;

internal static class AnalyzeSubmissionMapper
{
    public static AnalyzeSubmissionResponse ToDto(this BuildReport report)
    {
        return new AnalyzeSubmissionResponse(
            report.Id,
            report.Status.ToString(),
            report.IsSuccess(),
            report.Details,
            report.CreatedAt);
    }
}