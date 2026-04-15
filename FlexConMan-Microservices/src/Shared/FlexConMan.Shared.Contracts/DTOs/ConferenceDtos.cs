namespace FlexConMan.Shared.Contracts.DTOs;

public record ConferenceDto(
    int ConferenceId,
    int CcId,
    string Name,
    DateTime DateFrom,
    DateTime DateTo,
    string? ConferenceCenterName = null,
    IEnumerable<SessionDto>? Sessions = null
);

public record CreateConferenceRequest(
    int CcId,
    string Name,
    DateTime DateFrom,
    DateTime DateTo
);

public record UpdateConferenceRequest(
    string Name,
    DateTime DateFrom,
    DateTime DateTo
);

public record SessionDto(
    int SessionId,
    int ConferenceId,
    int RoomId,
    int PreId,
    int? ContingentId,
    DateTime Datetime,
    string? ConferenceName = null,
    string? RoomName = null,
    string? PresentationTitle = null,
    string? Speaker = null,
    int? RemainingOnlineQuota = null,
    int? RemainingBoxofficeQuota = null
);

public record CreateSessionRequest(
    int ConferenceId,
    int RoomId,
    int PreId,
    DateTime Datetime
);

public record UpdateSessionRequest(
    int RoomId,
    int PreId,
    DateTime Datetime
);

public record SessionAvailabilityDto(
    int SessionId,
    int RemainingOnlineQuota,
    int RemainingBoxofficeQuota
);

public record PresentationDto(
    int PreId,
    string Title,
    string? Speaker
);

public record CreatePresentationRequest(
    string Title,
    string? Speaker
);

public record UpdatePresentationRequest(
    string Title,
    string? Speaker
);

public record ContingentDto(
    int ContingentId,
    int RemainingBoxofficeQuota,
    int RemainingOnlineQuota
);

public record ReserveContingentRequest(
    int ContingentId,
    string ContingentType,
    int NumberOfTickets
);

public record ReleaseContingentRequest(
    int ContingentId,
    string ContingentType,
    int NumberOfTickets
);
