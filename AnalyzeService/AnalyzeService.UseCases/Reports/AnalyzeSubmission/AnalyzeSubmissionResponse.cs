namespace AnalyzeService.UseCases.Reports.AnalyzeSubmission;

public sealed record AnalyzeSubmissionResponse(
    Guid Id,
    string Status,
    bool IsSuccess,
    string Details,
    DateTime CreatedAt);