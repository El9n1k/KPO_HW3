namespace AnalyzeService.Models;

public sealed record Assignment
{
    public string Id { get; }

    public Assignment(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Assignment ID cannot be empty", nameof(id));

        Id = id.Trim();
    }
}