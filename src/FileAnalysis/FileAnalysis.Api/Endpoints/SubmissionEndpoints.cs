using FileAnalysis.Application;

namespace FileAnalysis.Api.Endpoints;

public static class SubmissionEndpoints
{
    public static WebApplication MapSubmissionEndpoints(this WebApplication app)
    {
        app.MapPost("/submissions", async (SubmitRequest request, SubmissionService submissionService,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var submission = await submissionService.SubmitAsync(request.StudentName,
                        request.AssignmentId, request.ArtifactId, cancellationToken);
                    if (submission is null)
                        return Results.Problem(
                            statusCode: StatusCodes.Status404NotFound,
                            title: "Artifact not found.",
                            detail: $"Artifact {request.ArtifactId} does not exist.");

                    return Results.Created($"/submissions/{submission.Id}/report",
                        SubmissionReportResponse.From(submission));
                }
                catch (ArgumentException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid submission.",
                        detail: exception.Message);
                }
                catch (ArtifactStorageUnavailableException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status503ServiceUnavailable,
                        title: "File storage is unavailable.",
                        detail: exception.Message);
                }
            })
            .WithSummary("Submit an artifact for build check")
            .Produces<SubmissionReportResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        app.MapGet("/submissions/{id:guid}/report", async (Guid id, SubmissionService submissionService,
                CancellationToken cancellationToken) =>
            {
                var submission = await submissionService.FindAsync(id, cancellationToken);
                if (submission is null)
                    return Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Submission not found.",
                        detail: $"Submission {id} does not exist.");

                return Results.Ok(SubmissionReportResponse.From(submission));
            })
            .WithSummary("Get build report of a submission")
            .Produces<SubmissionReportResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapGet("/assignments/{assignmentId}/reports", async (string assignmentId,
                SubmissionService submissionService, CancellationToken cancellationToken) =>
            {
                var submissions = await submissionService.ListByAssignmentAsync(assignmentId, cancellationToken);

                return Results.Ok(AssignmentReportsResponse.From(assignmentId, submissions));
            })
            .WithSummary("Get build reports of an assignment")
            .Produces<AssignmentReportsResponse>();

        return app;
    }
}
