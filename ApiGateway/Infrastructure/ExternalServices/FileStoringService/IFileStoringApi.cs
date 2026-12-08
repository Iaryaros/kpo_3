using ApiGateway.UseCases;
using Refit;

namespace ApiGateway.Infrastructure.ExternalServices.FileStoringService;

internal interface IFileStoringApi
{
    [Multipart]
    [Post("/artifacts")]
    Task<ApiResponse<UploadArtifactResponse>> UploadAsync([AliasAs("file")] StreamPart file);
}