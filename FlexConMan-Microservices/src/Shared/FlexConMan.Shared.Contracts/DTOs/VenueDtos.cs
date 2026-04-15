namespace FlexConMan.Shared.Contracts.DTOs;

public record ConferenceCenterDto(
    int CcId,
    string Name,
    string City,
    string Email,
    IEnumerable<RoomDto>? Rooms = null
);

public record CreateConferenceCenterRequest(
    string Name,
    string City,
    string Email
);

public record UpdateConferenceCenterRequest(
    string Name,
    string City,
    string Email
);

public record RoomDto(
    int RoomId,
    int CcId,
    string Name,
    int NumberOfSeats,
    string? ConferenceCenterName = null
);

public record CreateRoomRequest(
    int CcId,
    string Name,
    int NumberOfSeats
);

public record UpdateRoomRequest(
    string Name,
    int NumberOfSeats
);
