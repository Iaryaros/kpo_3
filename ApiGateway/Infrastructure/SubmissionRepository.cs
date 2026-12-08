using ApiGateway.Infrastructure.Data;
using ApiGateway.Models;
using ApiGateway.UseCases;

namespace ApiGateway.Infrastructure;

internal sealed class SubmissionRepository(
    JsonStorage<SubmissionDto> storage,
    TimeProvider timeProvider) : ISubmissionRepository
{
    private readonly object _lock = new();

    public Submission Save(string studentId, string assignmentId, Guid artifactId, Guid reportId, bool success, string details, DateTimeOffset createdAt)
    {
        lock (_lock)
        {
            var id = Guid.NewGuid();
            var dto = storage.Load();
            dto.Submissions[id] = new SubmissionRecord
            {
                Id = id,
                StudentId = studentId,
                AssignmentId = assignmentId,
                ArtifactId = artifactId,
                ReportId = reportId,
                Success = success,
                Details = details,
                CreatedAt = createdAt
            };
            storage.Save(dto);
            return new Submission(id, studentId, assignmentId, artifactId, reportId, success, details, createdAt);
        }
    }

    public IReadOnlyList<Submission> GetByAssignment(string assignmentId)
    {
        var dto = storage.Load();
        return dto.Submissions.Values
            .Where(r => r.AssignmentId == assignmentId)
            .Select(r => new Submission(r.Id, r.StudentId, r.AssignmentId, r.ArtifactId, r.ReportId, r.Success, r.Details, r.CreatedAt))
            .ToList();
    }
}