using FileStoringService.UseCases;

namespace FileStoringService.UseCases.Artifacts.GetArtifact;

internal sealed class GetArtifactRequestHandler(IArtifactRepository repository) : IGetArtifactRequestHandler
{
    public GetArtifactResponse? Handle(GetArtifactRequest request)
    {
        var artifact = repository.GetById(request.Id);
        return artifact is null
            ? null
            : new GetArtifactResponse(artifact.Id, artifact.FileName, artifact.ContentType, artifact.Size, artifact.UploadedAt);
    }
}