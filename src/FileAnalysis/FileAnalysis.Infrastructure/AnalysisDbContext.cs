using FileAnalysis.Domain.Submissions;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysis.Infrastructure;

public sealed class AnalysisDbContext : DbContext
{
    public AnalysisDbContext(DbContextOptions<AnalysisDbContext> options) : base(options)
    {
    }

    public DbSet<Submission> Submissions
    {
        get { return Set<Submission>(); }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Submission>(submission =>
        {
            submission.HasKey(s => s.Id);
            submission.Property(s => s.StudentName).HasMaxLength(Submission.MaxStudentNameLength);
            submission.Property(s => s.AssignmentId).HasMaxLength(Submission.MaxAssignmentIdLength);
            submission.Property(s => s.ArtifactId);
            submission.Property(s => s.FileName).HasMaxLength(Submission.MaxFileNameLength);
            submission.Property(s => s.SubmittedAt);
            submission.Property(s => s.IsSuccessful);
            submission.Property(s => s.Details);
            submission.HasIndex(s => s.AssignmentId);
        });
    }
}
