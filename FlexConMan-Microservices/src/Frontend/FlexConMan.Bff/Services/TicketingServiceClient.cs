using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FlexConMan.Shared.Contracts.DTOs;

namespace FlexConMan.Bff.Services;

public class TicketingServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public TicketingServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    private void SetAuthHeader(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<List<TicketDto>> GetTicketsAsync(string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync("/api/tickets");

        if (!response.IsSuccessStatusCode)
            return new List<TicketDto>();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<TicketDto>>(json, _jsonOptions) ?? new List<TicketDto>();
    }

    public async Task<TicketDto?> GetTicketAsync(int id, string token)
    {
        SetAuthHeader(token);
        var response = await _httpClient.GetAsync($"/api/tickets/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<TicketDto>(json, _jsonOptions);
    }

    public async Task<PurchaseTicketsResponse?> PurchaseTicketsAsync(PurchaseTicketsRequest request, string token)
    {
        SetAuthHeader(token);
        var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/api/tickets/purchase", content);

        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return new PurchaseTicketsResponse(false, json, null, null);
        }

        return JsonSerializer.Deserialize<PurchaseTicketsResponse>(json, _jsonOptions);
    }
}
