using FileAnalysisService.UseCases;
using FileAnalysisService.UseCases.Build.AnalyzeBuild;
using FileAnalysisService.UseCases.Build.GetAssignmentReports;
using FileAnalysisService.UseCases.Build.GetReport;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FileAnalysisService.Presentation.Endpoints;

public static class AnalyzeEndpoints
{
    public static WebApplication MapAnalyzeEndpoints(this WebApplication app)
    {
        app.MapGroup("/analyze").WithTags("Analysis").MapAnalyze();
        app.MapGroup("/reports").WithTags("Reports").MapGetReport();
        app.MapGroup("/assignments").WithTags("Assignments").MapAssignmentReports();
        return app;
    }

    private static RouteHandlerBuilder MapAnalyze(this RouteGroupBuilder g) => g.MapPost("", (AnalyzeBuildRequest req, IAnalyzeBuildRequestHandler h) =>
    {
        try { return Results.Ok(h.Handle(req)); }
        catch (UpstreamServiceException ex) { return Results.Json(new { error = ex.Message, detail = ex.Detail }, statusCode: ex.StatusCode); }
        catch (KeyNotFoundException ex) { return Results.Json(new { error = "artifact not found", detail = ex.Message }, statusCode: 404); }
    }).WithName("AnalyzeBuild").WithSummary("Run build heuristic on an artifact");

    private static RouteHandlerBuilder MapGetReport(this RouteGroupBuilder g) => g.MapGet("/{id:guid}", (Guid id, IGetReportRequestHandler h) =>
    {
        var r = h.Handle(new GetReportRequest(id));
        return r is null ? Results.NotFound(new { error = "report not found" }) : Results.Ok(r);
    }).WithName("GetReport").WithSummary("Get a build report by id");

    private static RouteHandlerBuilder MapAssignmentReports(this RouteGroupBuilder g) => g.MapGet("/{assignmentId}/reports",
        (string assignmentId, IGetAssignmentReportsRequestHandler h) => Results.Ok(h.Handle(new GetAssignmentReportsRequest(assignmentId))))
        .WithName("GetAssignmentReports").WithSummary("Get all build reports for an assignment");
}