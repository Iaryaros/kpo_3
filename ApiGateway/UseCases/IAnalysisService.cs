namespace ApiGateway.UseCases;

public interface IAnalysisService
{
    BuildReportResponse Analyze(Guid artifactId, string assignmentId, string studentId);
    AssignmentReportsResponse GetAssignmentReports(string assignmentId);
}