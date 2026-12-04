using AnalyzeService.Models;

namespace AnalyzeService.UseCases.Reports.AnalyzeSubmission;

internal sealed class AnalyzeSubmissionRequestHandler(IAnalyzeSubmissionRepository repository)
    : IAnalyzeSubmissionRequestHandler
{
    // Разрешённые расширения (возможное расширение критериев проверки программы)
    private static readonly string[] AllowedExtensions = [".zip"];

    public AnalyzeSubmissionResponse Handle(AnalyzeSubmissionRequest request)
    {
        var assignment = new Assignment(request.AssignmentId);
        var submission = new Submission(
            request.StudentName,
            request.ArtifactId,
            DateTime.UtcNow);

        var problems = CheckFile(request);
        var isSuccess = problems.Count == 0;
        var status = isSuccess ? BuildStatus.Success : BuildStatus.Failed;
        var details = isSuccess ? "All checks passed" : string.Join("; ", problems);

        var report = new BuildReport(
            Guid.NewGuid(),
            assignment,
            submission,
            status,
            details,
            DateTime.UtcNow);

        repository.Add(report);

        return report.ToDto();
    }

    private static List<string> CheckFile(AnalyzeSubmissionRequest request)
    {
        var problems = new List<string>();

        if (request.FileSize <= 0)
        {
            problems.Add("File is empty");
        }

        var extension = Path.GetExtension(request.FileName ?? "").ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            problems.Add("Only .zip archives are accepted");
        }

        return problems;
    }
}