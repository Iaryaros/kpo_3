namespace FileAnalysisService.UseCases.Build.AnalyzeBuild;

public sealed record AnalyzeBuildRequest(Guid ArtifactId, string AssignmentId, string StudentId);