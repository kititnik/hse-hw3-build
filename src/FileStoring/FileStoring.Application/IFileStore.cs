namespace FileStoring.Application;

public interface IFileStore
{
    Task<long> SaveAsync(Guid id, Stream content, CancellationToken cancellationToken);

    Task<Stream?> OpenReadAsync(Guid id, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
