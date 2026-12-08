using ApiGateway.Models;

namespace ApiGateway.UseCases;

public interface ISubmissionRepository
{
    Submission Save(string studentId, string assignmentId, Guid artifactId, Guid reportId, bool success, string details, DateTimeOffset createdAt);
    IReadOnlyList<Submission> GetByAssignment(string assignmentId);
}