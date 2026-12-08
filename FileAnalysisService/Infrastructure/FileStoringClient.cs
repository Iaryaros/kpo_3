using System.Net;
using FileAnalysisService.UseCases;

namespace FileAnalysisService.Infrastructure.ExternalServices.FileStoringService;

internal sealed class FileStoringClient(IFileStoringApi api) : IFileStoringService
{
    public byte[]? GetArtifactContent(Guid artifactId)
    {
        HttpResponseMessage response;
        try
        {
            response = api.GetArtifactContentAsync(artifactId).GetAwaiter().GetResult();
        }
        catch (HttpRequestException ex)
        {
            // Store недоступен при вызове из Analyze → 502 (Gateway пробрасывает).
            throw new UpstreamServiceException(502, "artifact fetch failed", ex.Message);
        }

        return response.StatusCode switch
        {
            HttpStatusCode.OK => response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult(),
            HttpStatusCode.NotFound => null,
            _ => throw new UpstreamServiceException(502, "artifact fetch failed", $"status {response.StatusCode}")
        };
    }
}