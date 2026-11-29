using FileStoring.Domain.Artifacts;

namespace FileStoring.Api;

public sealed record ArtifactResponse(Guid Id, string FileName, long Size, DateTimeOffset UploadedAt)
{
    public static ArtifactResponse From(Artifact artifact)
    {
        ArgumentNullException.ThrowIfNull(artifact);

        return new ArtifactResponse(artifact.Id, artifact.FileName, artifact.Size, artifact.UploadedAt);
    }
}
