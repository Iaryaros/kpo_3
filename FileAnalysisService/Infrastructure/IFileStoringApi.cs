using Refit;
using System.Net;

namespace FileAnalysisService.Infrastructure.ExternalServices.FileStoringService;

internal interface IFileStoringApi
{
    [Get("/artifacts/{id}/content")]
    Task<HttpResponseMessage> GetArtifactContentAsync(Guid id);
}