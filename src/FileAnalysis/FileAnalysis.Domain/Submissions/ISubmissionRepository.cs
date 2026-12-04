namespace FileAnalysis.Domain.Submissions;

public interface ISubmissionRepository
{
    Task AddAsync(Submission submission, CancellationToken cancellationToken);
    Task<Submission?> FindAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Submission>> ListByAssignmentAsync(string assignmentId, CancellationToken cancellationToken);
}
