namespace FileAnalysis.Domain.Submissions;

public sealed class Submission
{
    public const int MaxStudentNameLength = 200;
    public const int MaxAssignmentIdLength = 100;
    public const int MaxFileNameLength = 255;

    public Guid Id { get; }
    public string StudentName { get; }
    public string AssignmentId { get; }
    public Guid ArtifactId { get; }
    public string FileName { get; }
    public DateTimeOffset SubmittedAt { get; }
    public bool IsSuccessful { get; }
    public string Details { get; }

    public Submission(Guid id, string studentName, string assignmentId, Guid artifactId, string fileName,
        DateTimeOffset submittedAt, bool isSuccessful, string details)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Submission id must not be empty.", nameof(id));
        if (artifactId == Guid.Empty)
            throw new ArgumentException("Artifact id must not be empty.", nameof(artifactId));
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(details);

        Id = id;
        StudentName = Normalize(studentName, MaxStudentNameLength, nameof(studentName));
        AssignmentId = Normalize(assignmentId, MaxAssignmentIdLength, nameof(assignmentId));
        if (AssignmentId.Contains('/'))
            throw new ArgumentException("Assignment id must not contain '/'.", nameof(assignmentId));
        ArtifactId = artifactId;
        FileName = fileName;
        SubmittedAt = submittedAt;
        IsSuccessful = isSuccessful;
        Details = details;
    }

    private static string Normalize(string value, int maxLength, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, paramName);

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw new ArgumentException($"Value must not exceed {maxLength} characters.", paramName);

        return trimmed;
    }
}
