namespace ApiGateway.Models;

public sealed class Submission
{
    public Guid Id { get; }
    public string StudentId { get; }
    public string AssignmentId { get; }
    public Guid ArtifactId { get; }
    public Guid ReportId { get; }
    public bool Success { get; }
    public string Details { get; }
    public DateTimeOffset CreatedAt { get; }

    public Submission(Guid id, string studentId, string assignmentId, Guid artifactId, Guid reportId, bool success, string details, DateTimeOffset createdAt)
    {
        Id = id;
        StudentId = studentId;
        AssignmentId = assignmentId;
        ArtifactId = artifactId;
        ReportId = reportId;
        Success = success;
        Details = details;
        CreatedAt = createdAt;
    }
}