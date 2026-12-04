namespace AnalyzeService.Models;

public sealed record Submission
{
    public string StudentName { get; }
    public Guid ArtifactId { get; }
    public DateTime SubmittedAt { get; }

    public Submission(string studentName, Guid artifactId, DateTime submittedAt)
    {
        if (string.IsNullOrWhiteSpace(studentName))
            throw new ArgumentException("Student name cannot be empty", nameof(studentName));

        if (artifactId == Guid.Empty)
            throw new ArgumentException("Artifact ID cannot be empty", nameof(artifactId));

        StudentName = studentName.Trim();
        ArtifactId = artifactId;
        SubmittedAt = submittedAt;
    }
}