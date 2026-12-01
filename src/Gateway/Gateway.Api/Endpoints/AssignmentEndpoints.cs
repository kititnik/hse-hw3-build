using System.Text;
using Gateway.Api.Clients;
using Gateway.Api.Contracts;

namespace Gateway.Api.Endpoints;

public static class AssignmentEndpoints
{
    public static WebApplication MapAssignmentEndpoints(this WebApplication app)
    {
        app.MapGet("/assignments/{assignmentId}/reports", async (string assignmentId,
                AnalysisClient analysisClient, CancellationToken cancellationToken) =>
            {
                return Results.Ok(await analysisClient.GetAssignmentReportsAsync(assignmentId, cancellationToken));
            })
            .WithSummary("Get build reports of an assignment")
            .Produces<AssignmentReportsResponse>()
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        app.MapGet("/assignments/{assignmentId}/reports/view", async (string assignmentId,
                AnalysisClient analysisClient, CancellationToken cancellationToken) =>
            {
                var reports = await analysisClient.GetAssignmentReportsAsync(assignmentId, cancellationToken);

                return Results.Text(BuildLog.Render(reports), "text/plain", Encoding.UTF8);
            })
            .WithSummary("View build log of an assignment")
            .Produces<string>(StatusCodes.Status200OK, "text/plain")
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return app;
    }
}
