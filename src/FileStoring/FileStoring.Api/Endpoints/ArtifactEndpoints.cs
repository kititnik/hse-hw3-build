using FileStoring.Application;

namespace FileStoring.Api.Endpoints;

public static class ArtifactEndpoints
{
    public static WebApplication MapArtifactEndpoints(this WebApplication app)
    {
        app.MapPost("/artifacts", async (IFormFile file, ArtifactService artifactService,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    await using var content = file.OpenReadStream();
                    var artifact = await artifactService.UploadAsync(file.FileName, content, cancellationToken);

                    return Results.Created($"/artifacts/{artifact.Id}", ArtifactResponse.From(artifact));
                }
                catch (ArgumentException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid file.",
                        detail: exception.Message);
                }
            })
            .WithSummary("Store a file")
            .DisableAntiforgery()
            .Produces<ArtifactResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status413PayloadTooLarge);

        app.MapGet("/artifacts/{id:guid}", async (Guid id, ArtifactService artifactService,
                CancellationToken cancellationToken) =>
            {
                var artifactContent = await artifactService.OpenAsync(id, cancellationToken);
                if (artifactContent is null)
                    return ArtifactNotFound(id);

                return Results.File(artifactContent.Content, "application/octet-stream",
                    artifactContent.Artifact.FileName);
            })
            .WithSummary("Download file content")
            .Produces(StatusCodes.Status200OK, contentType: "application/octet-stream")
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapGet("/artifacts/{id:guid}/metadata", async (Guid id, ArtifactService artifactService,
                CancellationToken cancellationToken) =>
            {
                var artifact = await artifactService.FindAsync(id, cancellationToken);
                if (artifact is null)
                    return ArtifactNotFound(id);

                return Results.Ok(ArtifactResponse.From(artifact));
            })
            .WithSummary("Get file metadata")
            .Produces<ArtifactResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static IResult ArtifactNotFound(Guid id)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Artifact not found.",
            detail: $"Artifact {id} does not exist.");
    }
}
