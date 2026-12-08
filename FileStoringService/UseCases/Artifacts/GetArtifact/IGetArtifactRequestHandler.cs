namespace FileStoringService.UseCases.Artifacts.GetArtifact;

public interface IGetArtifactRequestHandler
{
    GetArtifactResponse? Handle(GetArtifactRequest request);
}