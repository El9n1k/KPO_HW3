using AnalyzeService.Models;

namespace AnalyzeService.UseCases.Reports.ListReports;

public interface IListReportsRepository
{
    List<BuildReport> GetAll();
}