using FileStoring.Application;

namespace FileStoring.Infrastructure;

public sealed class LocalFileStore : IFileStore
{
    private readonly string _rootPath;

    public LocalFileStore(string rootPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootPath);

        _rootPath = Path.GetFullPath(rootPath);
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<long> SaveAsync(Guid id, Stream content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);

        await using var file = File.Create(GetPath(id));
        await content.CopyToAsync(file, cancellationToken);

        return file.Length;
    }

    public Task<Stream?> OpenReadAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return Task.FromResult<Stream?>(File.OpenRead(GetPath(id)));
        }
        catch (FileNotFoundException)
        {
            return Task.FromResult<Stream?>(null);
        }
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        File.Delete(GetPath(id));

        return Task.CompletedTask;
    }

    private string GetPath(Guid id)
    {
        return Path.Combine(_rootPath, id.ToString());
    }
}
