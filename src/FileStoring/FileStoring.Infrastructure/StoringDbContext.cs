using FileStoring.Domain.Artifacts;
using Microsoft.EntityFrameworkCore;

namespace FileStoring.Infrastructure;

public sealed class StoringDbContext : DbContext
{
    public StoringDbContext(DbContextOptions<StoringDbContext> options) : base(options)
    {
    }

    public DbSet<Artifact> Artifacts
    {
        get { return Set<Artifact>(); }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artifact>(artifact =>
        {
            artifact.HasKey(a => a.Id);
            artifact.Property(a => a.FileName).HasMaxLength(Artifact.MaxFileNameLength);
            artifact.Property(a => a.Size);
            artifact.Property(a => a.UploadedAt);
        });
    }
}
