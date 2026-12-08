namespace FileStoringService.UseCases.Artifacts.UploadArtifact;

public interface IUploadArtifactRequestHandler
{
    UploadArtifactResponse Handle(UploadArtifactRequest request);
}