namespace AnalyzeService.UseCases.Reports.ListReports;

internal sealed class ListReportsRequestHandler(IListReportsRepository repository)
    : IListReportsRequestHandler
{
    public ListReportsResponse Handle()
    {
        var reports = repository.GetAll();

        return new ListReportsResponse(reports.Select(ListReportsMapper.ToDto).ToList());
    }
}