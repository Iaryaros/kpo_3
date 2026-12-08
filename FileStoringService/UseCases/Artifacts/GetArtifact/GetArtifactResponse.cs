namespace FileStoringService.UseCases.Artifacts.GetArtifact;

public sealed record GetArtifactResponse(Guid Id, string FileName, string ContentType, long Size, DateTimeOffset UploadedAt);