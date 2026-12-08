using FileStoringService.UseCases;

namespace FileStoringService.UseCases.Artifacts.UploadArtifact;

internal sealed class UploadArtifactRequestHandler(IArtifactRepository repository) : IUploadArtifactRequestHandler
{
    public UploadArtifactResponse Handle(UploadArtifactRequest request)
    {
        if (request.Content.Length == 0)
            throw new ArgumentException("File content is empty");

        var artifact = repository.Save(request.FileName, request.ContentType, request.Content);
        return new UploadArtifactResponse(artifact.Id, artifact.FileName, artifact.Size);
    }
}