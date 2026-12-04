namespace AnalyzeService.Models;

public sealed class BuildReport
{
    public Guid Id { get; }
    public Assignment Assignment { get; }
    public Submission Submission { get; }
    public BuildStatus Status { get; }
    public string Details { get; }
    public DateTime CreatedAt { get; }

    public bool IsSuccess()
    {
        return (Status == BuildStatus.Success);
    } 

    public BuildReport(
        Guid id,
        Assignment assignment,
        Submission submission,
        BuildStatus status,
        string details,
        DateTime createdAt)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Report ID cannot be empty", nameof(id));

        if (string.IsNullOrWhiteSpace(details))
            throw new ArgumentException("Details cannot be empty", nameof(details));

        Id = id;
        Assignment = assignment ?? throw new ArgumentNullException(nameof(assignment));
        Submission = submission ?? throw new ArgumentNullException(nameof(submission));
        Status = status;
        Details = details.Trim();
        CreatedAt = createdAt;
    }
}