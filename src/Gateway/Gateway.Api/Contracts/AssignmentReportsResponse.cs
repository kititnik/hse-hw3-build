namespace Gateway.Api.Contracts;

public sealed record AssignmentReportsResponse(
    string AssignmentId,
    int Total,
    int Passed,
    int Failed,
    IReadOnlyList<SubmissionReportResponse> Reports);
