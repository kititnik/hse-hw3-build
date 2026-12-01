using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Api.Clients;

public abstract class ServiceClient
{
    private readonly string _serviceName;

    protected ServiceClient(HttpClient httpClient, string serviceName)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceName);

        HttpClient = httpClient;
        _serviceName = serviceName;
    }

    protected HttpClient HttpClient { get; }

    protected async Task<T> SendAsync<T>(Func<Task<HttpResponseMessage>> send, CancellationToken cancellationToken)
    {
        HttpResponseMessage response;
        try
        {
            response = await send();
        }
        catch (HttpRequestException exception)
        {
            throw new DownstreamException(StatusCodes.Status503ServiceUnavailable,
                $"{_serviceName} is unavailable.", $"{_serviceName} is unreachable.", exception);
        }

        using (response)
        {
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
                       ?? throw new InvalidOperationException($"{_serviceName} returned an empty response.");

            var statusCode = (int)response.StatusCode;
            var problem = await ReadProblemAsync(response, cancellationToken);
            if (statusCode >= StatusCodes.Status500InternalServerError)
                throw new DownstreamException(StatusCodes.Status503ServiceUnavailable,
                    $"{_serviceName} is unavailable.",
                    problem?.Title ?? $"{_serviceName} responded with status {statusCode}.");

            throw new DownstreamException(statusCode, problem?.Title ?? response.ReasonPhrase ?? "Request failed.",
                problem?.Detail);
        }
    }

    private static async Task<ProblemDetails?> ReadProblemAsync(HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<ProblemDetails>(cancellationToken);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
