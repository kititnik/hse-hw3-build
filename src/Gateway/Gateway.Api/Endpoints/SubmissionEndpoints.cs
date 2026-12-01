using Gateway.Api.Clients;
using Gateway.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Api.Endpoints;

public static class SubmissionEndpoints
{
    public static WebApplication MapSubmissionEndpoints(this WebApplication app)
    {
        app.MapPost("/submissions", async ([FromForm] string studentName, [FromForm] string assignmentId,
                IFormFile file, StoreClient storeClient, AnalysisClient analysisClient,
                CancellationToken cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(studentName) || string.IsNullOrWhiteSpace(assignmentId))
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid submission.",
                        detail: "Student name and assignment id are required.");

                var artifact = await storeClient.UploadAsync(file, cancellationToken);

                try
                {
                    var report = await analysisClient.SubmitAsync(
                        new SubmitRequest(studentName, assignmentId, artifact.Id), cancellationToken);

                    return Results.Created($"/submissions/{report.SubmissionId}/report", report);
                }
                catch (DownstreamException exception)
                    when (exception.StatusCode == StatusCodes.Status503ServiceUnavailable)
                {
                    return Results.Problem(
                        statusCode: exception.StatusCode,
                        title: exception.Title,
                        detail: $"{exception.Detail} The file was stored as artifact {artifact.Id}.");
                }
            })
            .WithSummary("Submit homework: store the file and run the build check")
            .DisableAntiforgery()
            .Produces<SubmissionReportResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status413PayloadTooLarge)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        app.MapGet("/submissions/{id:guid}/report", async (Guid id, AnalysisClient analysisClient,
                CancellationToken cancellationToken) =>
            {
                return Results.Ok(await analysisClient.GetReportAsync(id, cancellationToken));
            })
            .WithSummary("Get build report of a submission")
            .Produces<SubmissionReportResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return app;
    }
}
