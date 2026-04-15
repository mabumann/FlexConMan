using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FlexConMan.Shared.Contracts.DTOs;

namespace FlexConMan.Bff.Services;

public class ConferenceServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public ConferenceServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    private void SetAuthHeader(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    // Conferences
    public async Task<List<ConferenceDto>> GetConferencesAsync(string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync("/api/conferences");

        if (!response.IsSuccessStatusCode)
            return new List<ConferenceDto>();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<ConferenceDto>>(json, _jsonOptions) ?? new List<ConferenceDto>();
    }

    public async Task<ConferenceDto?> GetConferenceAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync($"/api/conferences/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ConferenceDto>(json, _jsonOptions);
    }

    public async Task<ConferenceDto?> CreateConferenceAsync(CreateConferenceRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/api/conferences", content);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ConferenceDto>(json, _jsonOptions);
    }

    public async Task<bool> UpdateConferenceAsync(int id, UpdateConferenceRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"/api/conferences/{id}", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteConferenceAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.DeleteAsync($"/api/conferences/{id}");
        return response.IsSuccessStatusCode;
    }

    // Sessions
    public async Task<List<SessionDto>> GetSessionsAsync(string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync("/api/sessions");

        if (!response.IsSuccessStatusCode)
            return new List<SessionDto>();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<SessionDto>>(json, _jsonOptions) ?? new List<SessionDto>();
    }

    public async Task<SessionDto?> GetSessionAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync($"/api/sessions/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<SessionDto>(json, _jsonOptions);
    }

    public async Task<SessionDto?> CreateSessionAsync(CreateSessionRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/api/sessions", content);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<SessionDto>(json, _jsonOptions);
    }

    public async Task<bool> UpdateSessionAsync(int id, UpdateSessionRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"/api/sessions/{id}", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteSessionAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.DeleteAsync($"/api/sessions/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<SessionDto>> GetSessionsByConferenceAsync(int conferenceId, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync($"/api/conferences/{conferenceId}/sessions");

        if (!response.IsSuccessStatusCode)
            return new List<SessionDto>();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<SessionDto>>(json, _jsonOptions) ?? new List<SessionDto>();
    }

    // Presentations
    public async Task<List<PresentationDto>> GetPresentationsAsync(string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync("/api/presentations");

        if (!response.IsSuccessStatusCode)
            return new List<PresentationDto>();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<PresentationDto>>(json, _jsonOptions) ?? new List<PresentationDto>();
    }

    public async Task<PresentationDto?> GetPresentationAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync($"/api/presentations/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<PresentationDto>(json, _jsonOptions);
    }

    public async Task<PresentationDto?> CreatePresentationAsync(CreatePresentationRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/api/presentations", content);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<PresentationDto>(json, _jsonOptions);
    }

    public async Task<bool> UpdatePresentationAsync(int id, UpdatePresentationRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"/api/presentations/{id}", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeletePresentationAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.DeleteAsync($"/api/presentations/{id}");
        return response.IsSuccessStatusCode;
    }

    // Contingent
    public async Task<ContingentDto?> GetContingentAsync(int sessionId, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync($"/api/sessions/{sessionId}/availability");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ContingentDto>(json, _jsonOptions);
    }
}
