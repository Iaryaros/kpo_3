namespace FileStoringService.UseCases.Artifacts.UploadArtifact;

public sealed record UploadArtifactResponse(Guid ArtifactId, string FileName, long Size);