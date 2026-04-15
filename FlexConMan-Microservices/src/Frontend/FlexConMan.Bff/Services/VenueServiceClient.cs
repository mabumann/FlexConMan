using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FlexConMan.Shared.Contracts.DTOs;

namespace FlexConMan.Bff.Services;

public class VenueServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public VenueServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    private void SetAuthHeader(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    // Conference Centers
    public async Task<List<ConferenceCenterDto>> GetConferenceCentersAsync(string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync("/api/conference-centers");

        if (!response.IsSuccessStatusCode)
            return new List<ConferenceCenterDto>();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<ConferenceCenterDto>>(json, _jsonOptions) ?? new List<ConferenceCenterDto>();
    }

    public async Task<ConferenceCenterDto?> GetConferenceCenterAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync($"/api/conference-centers/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ConferenceCenterDto>(json, _jsonOptions);
    }

    public async Task<ConferenceCenterDto?> CreateConferenceCenterAsync(CreateConferenceCenterRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/api/conference-centers", content);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ConferenceCenterDto>(json, _jsonOptions);
    }

    public async Task<bool> UpdateConferenceCenterAsync(int id, UpdateConferenceCenterRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"/api/conference-centers/{id}", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteConferenceCenterAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.DeleteAsync($"/api/conference-centers/{id}");
        return response.IsSuccessStatusCode;
    }

    // Rooms
    public async Task<List<RoomDto>> GetRoomsAsync(string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync("/api/rooms");

        if (!response.IsSuccessStatusCode)
            return new List<RoomDto>();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<RoomDto>>(json, _jsonOptions) ?? new List<RoomDto>();
    }

    public async Task<RoomDto?> GetRoomAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync($"/api/rooms/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<RoomDto>(json, _jsonOptions);
    }

    public async Task<RoomDto?> CreateRoomAsync(CreateRoomRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/api/rooms", content);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<RoomDto>(json, _jsonOptions);
    }

    public async Task<bool> UpdateRoomAsync(int id, UpdateRoomRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"/api/rooms/{id}", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteRoomAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.DeleteAsync($"/api/rooms/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<RoomDto>> GetRoomsByConferenceCenterAsync(int conferenceCenterId, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync($"/api/conference-centers/{conferenceCenterId}/rooms");

        if (!response.IsSuccessStatusCode)
            return new List<RoomDto>();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<RoomDto>>(json, _jsonOptions) ?? new List<RoomDto>();
    }
}
