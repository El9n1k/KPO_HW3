using System.Text.Json;

namespace GatewayService.Infrastructure.Clients;

internal static class ResponseReader
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public static T Read<T>(HttpClient http, HttpRequestMessage request, string serviceName)
    {
        HttpResponseMessage response;

        try
        {
            response = http.Send(request);
        }
        catch (HttpRequestException)
        {
            throw new HttpRequestException($"{serviceName} service is unavailable");
        }
        catch (TaskCanceledException)
        {
            throw new HttpRequestException($"{serviceName} service did not answer in time");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"{serviceName} service returned error {(int)response.StatusCode}");
        }

        using var stream = response.Content.ReadAsStream();
        var result = JsonSerializer.Deserialize<T>(stream, SerializerOptions);

        return result ?? throw new HttpRequestException($"{serviceName} service returned empty answer");
    }
}