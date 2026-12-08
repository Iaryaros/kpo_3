using ApiGateway.UseCases;
using Refit;

namespace ApiGateway.Infrastructure.ExternalServices.FileAnalysisService;

internal interface IAnalysisApi
{
    [Post("/analyze")]
    Task<ApiResponse<BuildReportResponse>> AnalyzeAsync(AnalyzeRequest request);

    [Get("/assignments/{assignmentId}/reports")]
    Task<ApiResponse<AssignmentReportsResponse>> GetAssignmentReportsAsync(string assignmentId);
}