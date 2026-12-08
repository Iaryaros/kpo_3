using FileStoringService.UseCases.Artifacts.GetArtifact;
using FileStoringService.UseCases.Artifacts.GetArtifactContent;
using FileStoringService.UseCases.Artifacts.UploadArtifact;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FileStoringService.Presentation.Endpoints;

public static class ArtifactsEndpoints
{
    public static WebApplication MapArtifactsEndpoints(this WebApplication app)
    {
        app.MapGroup("/artifacts")
            .WithTags("Artifacts")
            .MapUploadArtifact()
            .MapGetArtifact()
            .MapGetArtifactContent();

        return app;
    }

    private static RouteGroupBuilder MapUploadArtifact(this RouteGroupBuilder group)
    {
        group.MapPost("", async (HttpRequest httpRequest, IUploadArtifactRequestHandler handler, CancellationToken ct) =>
        {
            var form = await httpRequest.ReadFormAsync(ct);
            var file = form.Files.FirstOrDefault();
            if (file is null)
                return Results.BadRequest(new { error = "No file in request" });

            await using var ms = new MemoryStream();
            await file.CopyToAsync(ms, ct);

            try
            {
                var response = handler.Handle(new UploadArtifactRequest(file.FileName, file.ContentType, ms.ToArray()));
                return Results.Ok(response);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("UploadArtifact")
        .WithSummary("Upload an artifact")
        .WithDescription("Accepts a file (multipart/form-data) and stores it. Returns the artifact id.");

        return group;
    }

    private static RouteGroupBuilder MapGetArtifact(this RouteGroupBuilder group)
    {
        group.MapGet("/{id}", (Guid id, IGetArtifactRequestHandler handler) =>
        {
            var response = handler.Handle(new GetArtifactRequest(id));
            return response is null
                ? Results.NotFound(new { error = "Artifact not found" })
                : Results.Ok(response);
        })
        .WithName("GetArtifact")
        .WithSummary("Get artifact metadata");

        return group;
    }

    private static RouteGroupBuilder MapGetArtifactContent(this RouteGroupBuilder group)
    {
        group.MapGet("/{id}/content", (Guid id, IGetArtifactContentRequestHandler handler) =>
        {
            var response = handler.Handle(new GetArtifactContentRequest(id));
            return response is null
                ? Results.NotFound(new { error = "Artifact not found" })
                : Results.File(response.Content, response.ContentType, response.FileName);
        })
        .WithName("GetArtifactContent")
        .WithSummary("Download artifact bytes");

        return group;
    }
}