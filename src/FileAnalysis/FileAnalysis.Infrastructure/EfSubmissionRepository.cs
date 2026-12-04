using FileAnalysis.Domain.Submissions;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysis.Infrastructure;

public sealed class EfSubmissionRepository : ISubmissionRepository
{
    private readonly AnalysisDbContext _dbContext;

    public EfSubmissionRepository(AnalysisDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task AddAsync(Submission submission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(submission);

        _dbContext.Submissions.Add(submission);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<Submission?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Submissions
            .AsNoTracking()
            .FirstOrDefaultAsync(submission => submission.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Submission>> ListByAssignmentAsync(string assignmentId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Submissions
            .AsNoTracking()
            .Where(submission => submission.AssignmentId == assignmentId)
            .OrderBy(submission => submission.SubmittedAt)
            .ToListAsync(cancellationToken);
    }
}
