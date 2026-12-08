namespace FileStoringService.UseCases.Artifacts.GetArtifactContent;

public sealed record GetArtifactContentResponse(byte[] Content, string ContentType, string FileName);