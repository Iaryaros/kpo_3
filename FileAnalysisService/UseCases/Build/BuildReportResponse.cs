namespace FileAnalysisService.UseCases.Build;

public sealed record BuildReportResponse(
    Guid ReportId,
    Guid ArtifactId,
    string AssignmentId,
    string StudentId,
    bool Success,
    string Details,
    DateTimeOffset CreatedAt);