using FileStoringService.Infrastructure.Data;
using FileStoringService.Infrastructure.Storage;
using FileStoringService.Models;
using FileStoringService.UseCases;

namespace FileStoringService.Infrastructure;

internal sealed class ArtifactRepository(
    JsonStorage<ArtifactDto> storage,
    IFileStorage fileStorage,
    TimeProvider timeProvider) : IArtifactRepository
{
    private readonly object _lock = new();

    public Artifact Save(string fileName, string contentType, byte[] content)
    {
        lock (_lock)
        {
            var id = Guid.NewGuid();
            var storedPath = fileStorage.Save(id, fileName, content);
            var uploadedAt = timeProvider.GetUtcNow();

            var dto = storage.Load();
            dto.Artifacts[id] = new ArtifactRecord
            {
                Id = id,
                FileName = fileName,
                ContentType = contentType,
                Size = content.Length,
                StoredPath = storedPath,
                UploadedAt = uploadedAt
            };
            storage.Save(dto);

            return new Artifact(id, fileName, contentType, content.Length, storedPath, uploadedAt);
        }
    }

    public Artifact? GetById(Guid id)
    {
        var dto = storage.Load();
        return dto.Artifacts.TryGetValue(id, out var r)
            ? new Artifact(r.Id, r.FileName, r.ContentType, r.Size, r.StoredPath, r.UploadedAt)
            : null;
    }

    public byte[]? GetContent(Guid id)
    {
        var dto = storage.Load();
        return dto.Artifacts.TryGetValue(id, out var r) ? fileStorage.Read(r.StoredPath) : null;
    }
}