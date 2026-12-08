namespace FileStoringService.UseCases.Artifacts.GetArtifactContent;

public interface IGetArtifactContentRequestHandler
{
    GetArtifactContentResponse? Handle(GetArtifactContentRequest request);
}