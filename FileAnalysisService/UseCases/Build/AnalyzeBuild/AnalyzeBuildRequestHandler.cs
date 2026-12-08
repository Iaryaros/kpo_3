using FileAnalysisService.Models;
using FileAnalysisService.UseCases;

namespace FileAnalysisService.UseCases.Build.AnalyzeBuild;

internal sealed class AnalyzeBuildRequestHandler(
    IFileStoringService fileStoring,
    IBuildReportRepository reports,
    TimeProvider timeProvider) : IAnalyzeBuildRequestHandler
{
    public BuildReportResponse Handle(AnalyzeBuildRequest request)
    {
        var content = fileStoring.GetArtifactContent(request.ArtifactId)
            ?? throw new KeyNotFoundException($"Artifact {request.ArtifactId} not found in Store");

        var (success, details) = BuildHeuristic.Analyze(content);
        var createdAt = timeProvider.GetUtcNow();
        var report = new BuildReport(Guid.NewGuid(), request.ArtifactId, request.AssignmentId, request.StudentId, success, details, createdAt);

        reports.Save(report);

        return new BuildReportResponse(report.Id, report.ArtifactId, report.AssignmentId, report.StudentId, report.Success, report.Details, report.CreatedAt);
    }
}