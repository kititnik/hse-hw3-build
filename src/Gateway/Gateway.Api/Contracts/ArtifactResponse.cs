namespace Gateway.Api.Contracts;

public sealed record ArtifactResponse(Guid Id, string FileName, long Size, DateTimeOffset UploadedAt);
