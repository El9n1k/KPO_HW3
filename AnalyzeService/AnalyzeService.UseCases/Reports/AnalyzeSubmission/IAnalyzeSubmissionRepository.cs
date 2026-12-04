using AnalyzeService.Models;

namespace AnalyzeService.UseCases.Reports.AnalyzeSubmission;

public interface IAnalyzeSubmissionRepository
{
    void Add(BuildReport report);
}