using System.Net.Http.Headers;
using System.Text.Json;
using FlexConMan.Shared.Contracts.DTOs;

namespace FlexConMan.ConferenceService.Services;

public class VenueServiceClient : IVenueServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<VenueServiceClient> _logger;

    public VenueServiceClient(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        ILogger<VenueServiceClient> logger)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<RoomDto?> GetRoomAsync(int roomId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Forward the authorization header
            var authHeader = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    AuthenticationHeaderValue.Parse(authHeader);
            }

            var response = await _httpClient.GetAsync($"/api/rooms/{roomId}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to get room {RoomId}: {StatusCode}",
                    roomId, response.StatusCode);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<RoomDto>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting room {RoomId}", roomId);
            return null;
        }
    }
}
