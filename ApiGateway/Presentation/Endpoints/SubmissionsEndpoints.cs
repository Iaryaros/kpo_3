using ApiGateway.UseCases;
using ApiGateway.UseCases.Submissions.GetAssignmentReports;
using ApiGateway.UseCases.Submissions.SubmitWork;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ApiGateway.Presentation.Endpoints;

public static class SubmissionsEndpoints
{
    public static WebApplication MapSubmissionsEndpoints(this WebApplication app)
    {
        app.MapGroup("/submissions").WithTags("Submissions").MapSubmitWork();
        app.MapGroup("/assignments").WithTags("Assignments").MapAssignmentReports();
        return app;
    }

    private static RouteHandlerBuilder MapSubmitWork(this RouteGroupBuilder g) => g.MapPost("",
        async (HttpRequest req, ISubmitWorkRequestHandler h, CancellationToken ct) =>
    {
        var form = await req.ReadFormAsync(ct);
        var studentId = form["studentId"].ToString();
        var assignmentId = form["assignmentId"].ToString();
        var file = form.Files.FirstOrDefault();
        if (string.IsNullOrEmpty(studentId) || string.IsNullOrEmpty(assignmentId) || file is null)
            return Results.BadRequest(new { error = "studentId, assignmentId and file are required" });

        await using var ms = new MemoryStream();
        await file.CopyToAsync(ms, ct);
        try
        {
            return Results.Ok(h.Handle(new SubmitWorkRequest(studentId, assignmentId, file.FileName, file.ContentType, ms.ToArray())));
        }
        catch (UpstreamServiceException ex) { return Results.Json(new { error = ex.Message, detail = ex.Detail }, statusCode: ex.StatusCode); }
    }).WithName("SubmitWork").WithSummary("Submit homework: store file + run analysis");

    private static RouteHandlerBuilder MapAssignmentReports(this RouteGroupBuilder g) => g.MapGet("/{assignmentId}/reports",
        (string assignmentId, IGetAssignmentReportsRequestHandler h) =>
        {
            try { return Results.Ok(h.Handle(new GetAssignmentReportsRequest(assignmentId))); }
            catch (UpstreamServiceException ex) { return Results.Json(new { error = ex.Message, detail = ex.Detail }, statusCode: ex.StatusCode); }
        }).WithName("GetAssignmentReports").WithSummary("Get all build reports for an assignment");
}