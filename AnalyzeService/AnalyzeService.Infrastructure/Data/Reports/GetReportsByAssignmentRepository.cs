using AnalyzeService.Models;
using AnalyzeService.UseCases.Reports.GetReportsByAssignment;

namespace AnalyzeService.Infrastructure.Data.Reports;

internal sealed class GetReportsByAssignmentRepository(IDataStorage storage)
    : IGetReportsByAssignmentRepository
{
    public List<BuildReport> GetByAssignment(string assignmentId)
    {
        var data = storage.Load();

        return data.Reports
            .Where(r => r.AssignmentId.Equals(assignmentId, StringComparison.OrdinalIgnoreCase))
            .Select(dto => DataMapper.ToEntity(dto))
            .ToList();
    }
}