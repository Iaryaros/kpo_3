using FileStoringService.UseCases;

namespace FileStoringService.UseCases.Artifacts.GetArtifactContent;

internal sealed class GetArtifactContentRequestHandler(IArtifactRepository repository) : IGetArtifactContentRequestHandler
{
    public GetArtifactContentResponse? Handle(GetArtifactContentRequest request)
    {
        var artifact = repository.GetById(request.Id);
        if (artifact is null) return null;

        var content = repository.GetContent(request.Id);
        if (content is null) return null;

        return new GetArtifactContentResponse(content, artifact.ContentType, artifact.FileName);
    }
}