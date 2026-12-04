namespace GatewayService.UseCases.Submissions.SubmitWork;

public sealed record SubmitWorkResponse(
    Guid ArtifactId,
    Guid ReportId,
    string Status,
    bool IsSuccess,
    string Details);