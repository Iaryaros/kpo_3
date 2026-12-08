namespace ApiGateway.UseCases;

public sealed record AnalyzeRequest(Guid ArtifactId, string AssignmentId, string StudentId);

public sealed record BuildReportResponse(
    Guid ReportId, Guid ArtifactId, string AssignmentId, string StudentId,
    bool Success, string Details, DateTimeOffset CreatedAt);

public sealed record AssignmentReportsResponse(string AssignmentId, IReadOnlyList<BuildReportResponse> Reports);

public sealed record UploadArtifactResponse(Guid ArtifactId, string FileName, long Size);