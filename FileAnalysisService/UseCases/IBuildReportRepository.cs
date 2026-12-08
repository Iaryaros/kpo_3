using FileAnalysisService.Models;

namespace FileAnalysisService.UseCases;

public interface IBuildReportRepository
{
    void Save(BuildReport report);
    BuildReport? GetById(Guid id);
    IReadOnlyList<BuildReport> GetByAssignment(string assignmentId);
}