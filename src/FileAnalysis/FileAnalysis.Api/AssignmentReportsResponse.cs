using FileAnalysis.Domain.Submissions;

namespace FileAnalysis.Api;

public sealed record AssignmentReportsResponse(
    string AssignmentId,
    int Total,
    int Passed,
    int Failed,
    IReadOnlyList<SubmissionReportResponse> Reports)
{
    public static AssignmentReportsResponse From(string assignmentId, IReadOnlyList<Submission> submissions)
    {
        ArgumentNullException.ThrowIfNull(submissions);

        var passed = submissions.Count(s => s.IsSuccessful);

        return new AssignmentReportsResponse(assignmentId, submissions.Count, passed, submissions.Count - passed,
            submissions.Select(SubmissionReportResponse.From).ToList());
    }
}
