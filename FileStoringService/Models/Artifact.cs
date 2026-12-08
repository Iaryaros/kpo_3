namespace FileStoringService.Models;

public sealed class Artifact
{
    public Guid Id { get; }
    public string FileName { get; }
    public string ContentType { get; }
    public long Size { get; }
    public string StoredPath { get; }
    public DateTimeOffset UploadedAt { get; }

    public Artifact(Guid id, string fileName, string contentType, long size, string storedPath, DateTimeOffset uploadedAt)
    {
        Id = id;
        FileName = fileName;
        ContentType = contentType;
        Size = size;
        StoredPath = storedPath;
        UploadedAt = uploadedAt;
    }
}