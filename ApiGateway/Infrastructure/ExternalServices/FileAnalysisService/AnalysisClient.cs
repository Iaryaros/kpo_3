using System.Net;
using ApiGateway.UseCases;
using Refit; 

namespace ApiGateway.Infrastructure.ExternalServices.FileAnalysisService;

internal sealed class AnalysisClient(IAnalysisApi api) : IAnalysisService
{
    public BuildReportResponse Analyze(Guid artifactId, string assignmentId, string studentId)
    {
        ApiResponse<BuildReportResponse> response;
        try { response = api.AnalyzeAsync(new AnalyzeRequest(artifactId, assignmentId, studentId)).GetAwaiter().GetResult(); }
        catch (HttpRequestException ex)
        {
            // Analyze недоступен -> 503
            throw new UpstreamServiceException(503, "analysis service unavailable", ex.Message);
        }
        return response.StatusCode switch
        {
            HttpStatusCode.OK => response.Content!,
            _ => throw new UpstreamServiceException(502, "analyze failed", $"status {response.StatusCode}")
        };
    }

    public AssignmentReportsResponse GetAssignmentReports(string assignmentId)
    {
        ApiResponse<AssignmentReportsResponse> response;
        try { response = api.GetAssignmentReportsAsync(assignmentId).GetAwaiter().GetResult(); }
        catch (HttpRequestException ex)
        {
            throw new UpstreamServiceException(503, "analysis service unavailable", ex.Message);
        }
        return response.StatusCode switch
        {
            HttpStatusCode.OK => response.Content!,
            _ => throw new UpstreamServiceException(502, "reports fetch failed", $"status {response.StatusCode}")
        };
    }
}