using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FlexConMan.Shared.Contracts.DTOs;

namespace FlexConMan.TicketingService.Services;

public class ConferenceServiceClient : IConferenceServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ConferenceServiceClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ConferenceServiceClient(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ConferenceServiceClient> logger)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    private void SetAuthHeader()
    {
        var authHeader = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.FirstOrDefault();
        if (!string.IsNullOrEmpty(authHeader))
        {
            _httpClient.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(authHeader);
        }
    }

    public async Task<SessionDto?> GetSessionAsync(int sessionId, CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            var response = await _httpClient.GetAsync($"/api/sessions/{sessionId}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to get session {SessionId}: {StatusCode}", sessionId, response.StatusCode);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<SessionDto>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session {SessionId}", sessionId);
            return null;
        }
    }

    public async Task<ContingentDto?> GetContingentAsync(int sessionId, CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            var response = await _httpClient.GetAsync($"/api/internal/contingent/{sessionId}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to get contingent for session {SessionId}: {StatusCode}",
                    sessionId, response.StatusCode);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<ContingentDto>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting contingent for session {SessionId}", sessionId);
            return null;
        }
    }

    public async Task<ContingentDto?> ReserveContingentAsync(
        int contingentId,
        string contingentType,
        int numberOfTickets,
        CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            var request = new ReserveContingentRequest(contingentId, contingentType, numberOfTickets);
            var json = JsonSerializer.Serialize(request);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/internal/contingent/reserve", httpContent, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning("Failed to reserve contingent {ContingentId}: {StatusCode} - {Error}",
                    contingentId, response.StatusCode, errorContent);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<ContingentDto>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reserving contingent {ContingentId}", contingentId);
            return null;
        }
    }

    public async Task<ContingentDto?> ReleaseContingentAsync(
        int contingentId,
        string contingentType,
        int numberOfTickets,
        CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            var request = new ReleaseContingentRequest(contingentId, contingentType, numberOfTickets);
            var json = JsonSerializer.Serialize(request);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/internal/contingent/release", httpContent, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to release contingent {ContingentId}: {StatusCode}",
                    contingentId, response.StatusCode);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<ContingentDto>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error releasing contingent {ContingentId}", contingentId);
            return null;
        }
    }
}
