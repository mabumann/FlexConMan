namespace FlexConMan.Shared.Contracts.Events;

public record TicketPurchaseRequestedEvent(
    Guid CorrelationId,
    string CustomerId,
    int SessionId,
    int TicketCount,
    string ContingentType
) : IntegrationEvent;

public record TicketPurchasedEvent(
    Guid CorrelationId,
    string CustomerId,
    int SessionId,
    int TicketCount,
    IEnumerable<int> TicketIds
) : IntegrationEvent;

public record TicketPurchaseFailedEvent(
    Guid CorrelationId,
    string CustomerId,
    int SessionId,
    string Reason
) : IntegrationEvent;

public record TicketCancelledEvent(
    int TicketId,
    string CustomerId,
    int SessionId
) : IntegrationEvent;
