namespace ApiGateway.UseCases.Submissions.SubmitWork;

public sealed record SubmitWorkResponse(Guid SubmissionId, Guid ArtifactId, Guid ReportId, bool Success, string Details);