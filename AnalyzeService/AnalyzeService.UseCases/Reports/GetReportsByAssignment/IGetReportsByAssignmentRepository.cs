using AnalyzeService.Models;

namespace AnalyzeService.UseCases.Reports.GetReportsByAssignment;

public interface IGetReportsByAssignmentRepository
{
    List<BuildReport> GetByAssignment(string assignmentId);
}