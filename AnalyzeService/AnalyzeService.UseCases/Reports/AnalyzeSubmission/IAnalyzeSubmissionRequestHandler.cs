namespace AnalyzeService.UseCases.Reports.AnalyzeSubmission;

public interface IAnalyzeSubmissionRequestHandler
{
    AnalyzeSubmissionResponse Handle(AnalyzeSubmissionRequest request);
}