namespace FileAnalysisService.Models;

public sealed class BuildReport
{
    public Guid Id { get; }
    public Guid ArtifactId { get; }
    public string AssignmentId { get; }
    public string StudentId { get; }
    public bool Success { get; }
    public string Details { get; }
    public DateTimeOffset CreatedAt { get; }

    public BuildReport(Guid id, Guid artifactId, string assignmentId, string studentId, bool success, string details, DateTimeOffset createdAt)
    {
        Id = id;
        ArtifactId = artifactId;
        AssignmentId = assignmentId;
        StudentId = studentId;
        Success = success;
        Details = details;
        CreatedAt = createdAt;
    }
}