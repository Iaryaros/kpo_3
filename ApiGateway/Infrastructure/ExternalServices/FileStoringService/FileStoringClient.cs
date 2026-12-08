using System.Net;
using ApiGateway.UseCases;
using Refit;

namespace ApiGateway.Infrastructure.ExternalServices.FileStoringService;

internal sealed class FileStoringClient(IFileStoringApi api) : IFileStoringService
{
    public Guid Upload(byte[] content, string fileName, string contentType)
    {
        using var stream = new MemoryStream(content);
        var part = new StreamPart(stream, fileName, contentType);
        ApiResponse<UploadArtifactResponse> response;
        try { response = api.UploadAsync(part).GetAwaiter().GetResult(); }
        catch (HttpRequestException ex)
        {
            // Store недоступен -> 503
            throw new UpstreamServiceException(503, "file storing service unavailable", ex.Message);
        }
        return response.StatusCode switch
        {
            HttpStatusCode.OK => response.Content!.ArtifactId,
            _ => throw new UpstreamServiceException(502, "artifact upload failed", $"status {response.StatusCode}")
        };
    }
}