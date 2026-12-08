namespace ApiGateway.UseCases.Submissions.SubmitWork;

public sealed record SubmitWorkRequest(string StudentId, string AssignmentId, string FileName, string ContentType, byte[] Content);