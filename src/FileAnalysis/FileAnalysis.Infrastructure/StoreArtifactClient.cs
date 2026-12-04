using System.Net;
using FileAnalysis.Application;

namespace FileAnalysis.Infrastructure;

public sealed class StoreArtifactClient : IArtifactClient
{
    private readonly HttpClient _httpClient;

    public StoreArtifactClient(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        _httpClient = httpClient;
    }

    public async Task<ArtifactFile?> DownloadAsync(Guid artifactId, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.GetAsync($"artifacts/{artifactId}", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;
            if (!response.IsSuccessStatusCode)
                throw new ArtifactStorageUnavailableException(
                    $"File storage responded with status {(int)response.StatusCode}.");

            var content = await response.Content.ReadAsByteArrayAsync(cancellationToken);
            var fileName = response.Content.Headers.ContentDisposition?.FileNameStar ?? artifactId.ToString();

            return new ArtifactFile(fileName, new MemoryStream(content));
        }
        catch (HttpRequestException exception)
        {
            throw new ArtifactStorageUnavailableException("File storage is unreachable.", exception);
        }
    }
}
