using FileAnalysis.Domain.Submissions;

namespace FileAnalysis.Application;

public sealed class SubmissionService
{
    private readonly ISubmissionRepository _submissionRepository;
    private readonly IArtifactClient _artifactClient;
    private readonly BuildAnalyzer _buildAnalyzer;

    public SubmissionService(ISubmissionRepository submissionRepository, IArtifactClient artifactClient,
        BuildAnalyzer buildAnalyzer)
    {
        ArgumentNullException.ThrowIfNull(submissionRepository);
        ArgumentNullException.ThrowIfNull(artifactClient);
        ArgumentNullException.ThrowIfNull(buildAnalyzer);

        _submissionRepository = submissionRepository;
        _artifactClient = artifactClient;
        _buildAnalyzer = buildAnalyzer;
    }

    public async Task<Submission?> SubmitAsync(string studentName, string assignmentId, Guid artifactId,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(studentName);
        ArgumentException.ThrowIfNullOrWhiteSpace(assignmentId);

        var artifactFile = await _artifactClient.DownloadAsync(artifactId, cancellationToken);
        if (artifactFile is null)
            return null;

        await using var content = artifactFile.Content;
        var (isSuccessful, details) = _buildAnalyzer.Analyze(artifactFile.FileName, content);
        var submission = new Submission(Guid.NewGuid(), studentName, assignmentId, artifactId,
            artifactFile.FileName, DateTimeOffset.UtcNow, isSuccessful, details);

        await _submissionRepository.AddAsync(submission, cancellationToken);

        return submission;
    }

    public Task<Submission?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        return _submissionRepository.FindAsync(id, cancellationToken);
    }

    public Task<IReadOnlyList<Submission>> ListByAssignmentAsync(string assignmentId,
        CancellationToken cancellationToken)
    {
        return _submissionRepository.ListByAssignmentAsync(assignmentId, cancellationToken);
    }
}
