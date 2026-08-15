using System.Net.Http.Json;

namespace BaleMessenger.Services;

public class HttpRequestClient
{
    private readonly HttpClient _httpClient;

    public HttpRequestClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<T> SendPostRequestAsync<T>(
        string url,
        object data)
    {
        var response = await _httpClient.PostAsJsonAsync(url, data);

        return await response.Content.ReadFromJsonAsync<T>();
    }
}