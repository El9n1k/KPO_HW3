namespace AnalyzeService.UseCases.Reports.AnalyzeSubmission;

public sealed record AnalyzeSubmissionRequest(
    string StudentName,
    string AssignmentId,
    Guid ArtifactId,
    string FileName,
    long FileSize);