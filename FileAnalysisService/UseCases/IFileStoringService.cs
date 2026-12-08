namespace FileAnalysisService.UseCases;

public interface IFileStoringService
{
    byte[]? GetArtifactContent(Guid artifactId);
}