using FileAnalysis.Domain.Submissions;

namespace FileAnalysis.Api;

public sealed record SubmissionReportResponse(
    Guid SubmissionId,
    string StudentName,
    string AssignmentId,
    Guid ArtifactId,
    string FileName,
    DateTimeOffset SubmittedAt,
    string Status,
    bool IsSuccessful,
    string Details)
{
    public static SubmissionReportResponse From(Submission submission)
    {
        ArgumentNullException.ThrowIfNull(submission);

        return new SubmissionReportResponse(submission.Id, submission.StudentName, submission.AssignmentId,
            submission.ArtifactId, submission.FileName, submission.SubmittedAt,
            submission.IsSuccessful ? "Passed" : "Failed", submission.IsSuccessful, submission.Details);
    }
}
