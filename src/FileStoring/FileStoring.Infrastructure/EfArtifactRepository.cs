using FileStoring.Domain.Artifacts;
using Microsoft.EntityFrameworkCore;

namespace FileStoring.Infrastructure;

public sealed class EfArtifactRepository : IArtifactRepository
{
    private readonly StoringDbContext _dbContext;

    public EfArtifactRepository(StoringDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task AddAsync(Artifact artifact, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(artifact);

        _dbContext.Artifacts.Add(artifact);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<Artifact?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Artifacts
            .AsNoTracking()
            .FirstOrDefaultAsync(artifact => artifact.Id == id, cancellationToken);
    }
}
