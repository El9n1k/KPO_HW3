using AnalyzeService.Models;
using AnalyzeService.UseCases.Reports.ListReports;

namespace AnalyzeService.Infrastructure.Data.Reports;

internal sealed class ListReportsRepository(IDataStorage storage)
    : IListReportsRepository
{
    public List<BuildReport> GetAll()
    {
        var data = storage.Load();

        return data.Reports
            .Select(dto => DataMapper.ToEntity(dto))
            .ToList();
    }
}