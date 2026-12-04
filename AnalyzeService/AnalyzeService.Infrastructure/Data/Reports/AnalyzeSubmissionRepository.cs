using AnalyzeService.Models;
using AnalyzeService.UseCases.Reports.AnalyzeSubmission;

namespace AnalyzeService.Infrastructure.Data.Reports;

internal sealed class AnalyzeSubmissionRepository(IDataStorage storage)
    : IAnalyzeSubmissionRepository
{
    private static readonly object locker = new();
    public void Add(BuildReport report)
    {
        lock (locker)
        {
            var data = storage.Load();

            data.Reports.Add(report.ToDto());

            storage.Save(data);
        }
    }
}