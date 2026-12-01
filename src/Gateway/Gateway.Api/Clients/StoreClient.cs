using Gateway.Api.Contracts;

namespace Gateway.Api.Clients;

public sealed class StoreClient : ServiceClient
{
    public StoreClient(HttpClient httpClient) : base(httpClient, "File storage")
    {
    }

    public async Task<ArtifactResponse> UploadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);

        await using var stream = file.OpenReadStream();
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(stream), "file", file.FileName);

        return await SendAsync<ArtifactResponse>(() => HttpClient.PostAsync("artifacts", content, cancellationToken),
            cancellationToken);
    }
}
