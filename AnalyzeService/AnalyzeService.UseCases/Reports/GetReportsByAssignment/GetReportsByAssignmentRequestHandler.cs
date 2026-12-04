namespace AnalyzeService.UseCases.Reports.GetReportsByAssignment;

internal sealed class GetReportsByAssignmentRequestHandler(IGetReportsByAssignmentRepository repository)
    : IGetReportsByAssignmentRequestHandler
{
    public GetReportsByAssignmentResponse Handle(GetReportsByAssignmentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.AssignmentId))
        {
            throw new ArgumentException("Assignment id is required");
        }

        var reports = repository.GetByAssignment(request.AssignmentId);

        return new GetReportsByAssignmentResponse(
            request.AssignmentId,
            reports.Select(GetReportsByAssignmentMapper.ToDto).ToList());
    }
}