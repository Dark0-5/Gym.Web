using Gym.Mobile.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Gym.Mobile.Services;

public class ApiService
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiService()
    {
        _http = new HttpClient();

        // Android: https://10.0.2.2:7169
        // Windows: https://localhost:7169
        _http.BaseAddress = new Uri("https://localhost:7169/");
    }

    public async Task<string> LoginAsync(string email, string password)
    {
        var body = JsonSerializer.Serialize(new { email, password });
        var content = new StringContent(body, Encoding.UTF8, "application/json");

        var res = await _http.PostAsync("api/auth/login", content);
        var json = await res.Content.ReadAsStringAsync();

        if (!res.IsSuccessStatusCode)
            throw new Exception(json);

        var data = JsonSerializer.Deserialize<LoginResponse>(json, _jsonOptions)!;
        return data.Token;
    }

    public async Task<ActiveSubscriptionResponse> GetActiveSubscriptionAsync(string token)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _http.GetAsync("api/subscriptions/me/active");
        var json = await res.Content.ReadAsStringAsync();

        if (!res.IsSuccessStatusCode)
            throw new Exception(json);

        return JsonSerializer.Deserialize<ActiveSubscriptionResponse>(json, _jsonOptions)!;
    }

    public async Task<string> CheckInAsync(string token)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _http.PostAsync("api/visits/me/checkin", null);
        var json = await res.Content.ReadAsStringAsync();

        if (!res.IsSuccessStatusCode)
            throw new Exception(json);

        return json;
    }
}
