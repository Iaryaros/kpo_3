namespace FileStoringService.UseCases.Artifacts.UploadArtifact;

public sealed record UploadArtifactRequest(string FileName, string ContentType, byte[] Content);