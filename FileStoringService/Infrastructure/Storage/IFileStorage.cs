namespace FileStoringService.Infrastructure.Storage;

internal interface IFileStorage
{
    string Save(Guid id, string fileName, byte[] content);
    byte[]? Read(string storedPath);
}