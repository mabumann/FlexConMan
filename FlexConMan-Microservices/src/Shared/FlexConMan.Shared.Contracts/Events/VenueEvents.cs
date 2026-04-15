namespace FlexConMan.Shared.Contracts.Events;

public record RoomCreatedEvent(
    int RoomId,
    int CcId,
    string Name,
    int NumberOfSeats
) : IntegrationEvent;

public record RoomUpdatedEvent(
    int RoomId,
    int CcId,
    string Name,
    int NumberOfSeats
) : IntegrationEvent;

public record RoomDeletedEvent(
    int RoomId
) : IntegrationEvent;

public record RoomCapacityChangedEvent(
    int RoomId,
    int OldCapacity,
    int NewCapacity
) : IntegrationEvent;

public record ConferenceCenterDeletedEvent(
    int CcId
) : IntegrationEvent;
