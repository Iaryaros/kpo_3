namespace ApiGateway.UseCases;

public interface IFileStoringService
{
    Guid Upload(byte[] content, string fileName, string contentType);
}