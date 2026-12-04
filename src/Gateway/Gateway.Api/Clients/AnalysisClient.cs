using Gateway.Api.Contracts;

namespace Gateway.Api.Clients;

public sealed class AnalysisClient : ServiceClient
{
    public AnalysisClient(HttpClient httpClient) : base(httpClient, "Analysis service")
    {
    }

    public Task<SubmissionReportResponse> SubmitAsync(SubmitRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return SendAsync<SubmissionReportResponse>(
            () => HttpClient.PostAsJsonAsync("submissions", request, cancellationToken), cancellationToken);
    }

    public Task<SubmissionReportResponse> GetReportAsync(Guid submissionId, CancellationToken cancellationToken)
    {
        return SendAsync<SubmissionReportResponse>(
            () => HttpClient.GetAsync($"submissions/{submissionId}/report", cancellationToken), cancellationToken);
    }

    public Task<AssignmentReportsResponse> GetAssignmentReportsAsync(string assignmentId,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assignmentId);

        return SendAsync<AssignmentReportsResponse>(
            () => HttpClient.GetAsync($"assignments/{Uri.EscapeDataString(assignmentId)}/reports",
                cancellationToken), cancellationToken);
    }
}
