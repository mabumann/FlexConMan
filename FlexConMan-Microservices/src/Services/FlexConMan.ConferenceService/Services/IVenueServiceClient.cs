using FlexConMan.Shared.Contracts.DTOs;

namespace FlexConMan.ConferenceService.Services;

public interface IVenueServiceClient
{
    Task<RoomDto?> GetRoomAsync(int roomId, CancellationToken cancellationToken = default);
}
