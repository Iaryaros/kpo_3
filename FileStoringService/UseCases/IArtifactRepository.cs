using FileStoringService.Models;

namespace FileStoringService.UseCases;

public interface IArtifactRepository
{
    Artifact Save(string fileName, string contentType, byte[] content);
    Artifact? GetById(Guid id);
    byte[]? GetContent(Guid id);
}