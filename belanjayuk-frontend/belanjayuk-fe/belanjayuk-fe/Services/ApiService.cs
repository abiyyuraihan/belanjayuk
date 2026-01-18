using System.Net.Http;
using System.Text;
using System.Text.Json;

public class ApiService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public ApiService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;

        _http.BaseAddress = new Uri(_config["ApiSettings:BaseUrl"]!);
    }

    public async Task<(bool success, string? errorMessage, T? data)> PostAsync<T>(
        string url,
        object body)
    {
        var json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _http.PostAsync(url, content);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return (false, responseBody, default);
        }

        T? result = default;

        if (!string.IsNullOrWhiteSpace(responseBody))
        {
            result = JsonSerializer.Deserialize<T>(
                responseBody,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }

        return (true, null, result);
    }

    public async Task<T?> GetAsync<T>(string url)
    {
        var response = await _http.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            return default;

        var result = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<T>(
            result,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }

    public async Task<bool> DeleteAsync(string url)
    {
        var response = await _http.DeleteAsync(url);
        return response.IsSuccessStatusCode;
    }
}
