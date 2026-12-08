using System.IO;

namespace FileStoringService.Infrastructure.Storage;

internal sealed class LocalFileStorage(string rootDirectory) : IFileStorage
{
    public string Save(Guid id, string fileName, byte[] content)
    {
        Directory.CreateDirectory(rootDirectory);
        var ext = Path.GetExtension(fileName);
        var path = Path.Combine(rootDirectory, $"{id}{ext}");
        File.WriteAllBytes(path, content);
        return path;
    }

    public byte[]? Read(string storedPath)
    {
        return File.Exists(storedPath) ? File.ReadAllBytes(storedPath) : null;
    }
}