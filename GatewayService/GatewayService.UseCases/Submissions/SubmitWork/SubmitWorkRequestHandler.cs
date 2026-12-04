using GatewayService.UseCases.Clients;

namespace GatewayService.UseCases.Submissions.SubmitWork;

internal sealed class SubmitWorkRequestHandler(IStoreClient storeClient, IAnalyzeClient analyzeClient)
    : ISubmitWorkRequestHandler
{
    public SubmitWorkResponse Handle(SubmitWorkRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.StudentName))
        {
            throw new ArgumentException("Student name is required");
        }

        if (string.IsNullOrWhiteSpace(request.AssignmentId))
        {
            throw new ArgumentException("Assignment id is required");
        }

        var file = storeClient.SaveFile(request.FileName, request.ContentType, request.Content);

        AnalyzeResult report;
        try
        {
            report = analyzeClient.Analyze(
                request.StudentName,
                request.AssignmentId,
                file.Id,
                file.FileName,
                file.SizeBytes);
        }
        catch (HttpRequestException)
        {
            throw new HttpRequestException(
                $"Analyze service is unavailable. The file was saved, artifact id: {file.Id}");
        }

        return new SubmitWorkResponse(
            file.Id,
            report.Id,
            report.Status,
            report.IsSuccess,
            report.Details);
    }
}