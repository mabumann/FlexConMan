namespace FlexConMan.Shared.Contracts.Events;

public record SessionCreatedEvent(
    int SessionId,
    int ConferenceId,
    int RoomId,
    int PreId,
    int ContingentId,
    DateTime Datetime
) : IntegrationEvent;

public record SessionUpdatedEvent(
    int SessionId,
    int ConferenceId,
    int RoomId,
    int PreId,
    DateTime Datetime
) : IntegrationEvent;

public record SessionDeletedEvent(
    int SessionId,
    int? ContingentId
) : IntegrationEvent;

public record SessionCancelledEvent(
    int SessionId,
    int ContingentId,
    string Reason
) : IntegrationEvent;

public record ContingentReservedEvent(
    Guid CorrelationId,
    int ContingentId,
    int SessionId,
    string ContingentType,
    int NumberOfTickets,
    int RemainingQuota
) : IntegrationEvent;

public record ContingentReservationFailedEvent(
    Guid CorrelationId,
    int ContingentId,
    int SessionId,
    string Reason
) : IntegrationEvent;

public record ContingentReleasedEvent(
    int ContingentId,
    int SessionId,
    string ContingentType,
    int NumberOfTickets
) : IntegrationEvent;
