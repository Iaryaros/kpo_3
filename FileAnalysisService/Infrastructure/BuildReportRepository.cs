using FileAnalysisService.Infrastructure.Data;
using FileAnalysisService.Models;
using FileAnalysisService.UseCases;

namespace FileAnalysisService.Infrastructure;

internal sealed class BuildReportRepository(
    JsonStorage<BuildReportDto> storage,
    TimeProvider timeProvider) : IBuildReportRepository
{
    private readonly object _lock = new();

    public void Save(BuildReport report)
    {
        lock (_lock)
        {
            var dto = storage.Load();
            dto.Reports[report.Id] = new BuildReportRecord
            {
                Id = report.Id,
                ArtifactId = report.ArtifactId,
                AssignmentId = report.AssignmentId,
                StudentId = report.StudentId,
                Success = report.Success,
                Details = report.Details,
                CreatedAt = report.CreatedAt
            };
            storage.Save(dto);
        }
    }

    public BuildReport? GetById(Guid id)
    {
        var dto = storage.Load();
        return dto.Reports.TryGetValue(id, out var r) ? FromRecord(r) : null;
    }

    public IReadOnlyList<BuildReport> GetByAssignment(string assignmentId)
    {
        var dto = storage.Load();
        return dto.Reports.Values
            .Where(r => r.AssignmentId == assignmentId)
            .Select(FromRecord)
            .ToList();
    }

    private static BuildReport FromRecord(BuildReportRecord r) =>
        new(r.Id, r.ArtifactId, r.AssignmentId, r.StudentId, r.Success, r.Details, r.CreatedAt);
}