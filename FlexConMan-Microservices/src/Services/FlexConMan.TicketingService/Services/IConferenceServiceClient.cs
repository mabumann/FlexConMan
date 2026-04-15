using FlexConMan.Shared.Contracts.DTOs;

namespace FlexConMan.TicketingService.Services;

public interface IConferenceServiceClient
{
    Task<SessionDto?> GetSessionAsync(int sessionId, CancellationToken cancellationToken = default);
    Task<ContingentDto?> GetContingentAsync(int sessionId, CancellationToken cancellationToken = default);
    Task<ContingentDto?> ReserveContingentAsync(int contingentId, string contingentType, int numberOfTickets, CancellationToken cancellationToken = default);
    Task<ContingentDto?> ReleaseContingentAsync(int contingentId, string contingentType, int numberOfTickets, CancellationToken cancellationToken = default);
}
