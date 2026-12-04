using FileStoring.Domain.Artifacts;

namespace FileStoring.Application;

public sealed class ArtifactService
{
    private readonly IArtifactRepository _artifactRepository;
    private readonly IFileStore _fileStore;

    public ArtifactService(IArtifactRepository artifactRepository, IFileStore fileStore)
    {
        ArgumentNullException.ThrowIfNull(artifactRepository);
        ArgumentNullException.ThrowIfNull(fileStore);

        _artifactRepository = artifactRepository;
        _fileStore = fileStore;
    }

    public async Task<Artifact> UploadAsync(string fileName, Stream content, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentNullException.ThrowIfNull(content);

        var id = Guid.NewGuid();
        var size = await _fileStore.SaveAsync(id, content, cancellationToken);

        try
        {
            var artifact = new Artifact(id, fileName, size, DateTimeOffset.UtcNow);
            await _artifactRepository.AddAsync(artifact, cancellationToken);

            return artifact;
        }
        catch
        {
            await _fileStore.DeleteAsync(id, CancellationToken.None);
            throw;
        }
    }

    public Task<Artifact?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        return _artifactRepository.FindAsync(id, cancellationToken);
    }

    public async Task<ArtifactContent?> OpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var artifact = await _artifactRepository.FindAsync(id, cancellationToken);
        if (artifact is null)
            return null;

        var content = await _fileStore.OpenReadAsync(id, cancellationToken)
                      ?? throw new InvalidOperationException($"Content of artifact {id} is missing in the file store.");

        return new ArtifactContent(artifact, content);
    }
}
