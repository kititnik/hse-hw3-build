namespace FileAnalysis.Application;

public interface IArtifactClient
{
    Task<ArtifactFile?> DownloadAsync(Guid artifactId, CancellationToken cancellationToken);
}
