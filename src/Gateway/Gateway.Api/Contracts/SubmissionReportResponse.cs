namespace Gateway.Api.Contracts;

public sealed record SubmissionReportResponse(
    Guid SubmissionId,
    string StudentName,
    string AssignmentId,
    Guid ArtifactId,
    string FileName,
    DateTimeOffset SubmittedAt,
    string Status,
    bool IsSuccessful,
    string Details);
