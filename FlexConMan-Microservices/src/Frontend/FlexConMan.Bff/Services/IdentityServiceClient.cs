using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FlexConMan.Shared.Contracts.DTOs;

namespace FlexConMan.Bff.Services;

public class IdentityServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public IdentityServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/api/auth/login", content);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<LoginResponse>(json, _jsonOptions);
    }

    public async Task<bool> RegisterAsync(RegisterRequest request)
    {
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/api/auth/register", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<LoginResponse?> RefreshTokenAsync(string refreshToken)
    {
        var request = new { RefreshToken = refreshToken };
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/api/auth/refresh", content);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<LoginResponse>(json, _jsonOptions);
    }

    public async Task<List<UserDto>> GetUsersAsync(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _httpClient.GetAsync("/api/users");

        if (!response.IsSuccessStatusCode)
            return new List<UserDto>();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<UserDto>>(json, _jsonOptions) ?? new List<UserDto>();
    }

    public async Task<UserDto?> GetUserAsync(string id, string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _httpClient.GetAsync($"/api/users/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<UserDto>(json, _jsonOptions);
    }

    public async Task<bool> UpdateUserAsync(string id, UpdateUserRequest request, string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"/api/users/{id}", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteUserAsync(string id, string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _httpClient.DeleteAsync($"/api/users/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateRolesAsync(string id, UpdateRolesRequest request, string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"/api/users/{id}/roles", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ChangePasswordAsync(string id, ChangePasswordRequest request, string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"/api/users/{id}/password", content);
        return response.IsSuccessStatusCode;
    }
}
