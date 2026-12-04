namespace GatewayService.UseCases.Submissions.SubmitWork;

public sealed record SubmitWorkRequest(
    string StudentName,
    string AssignmentId,
    string FileName,
    string ContentType,
    byte[] Content);