namespace FlexConMan.Shared.Contracts.DTOs;

public record TicketDto(
    int OrderId,
    string CustomerId,
    int SessionId,
    string? CustomerEmail = null,
    string? ConferenceName = null,
    string? PresentationTitle = null,
    DateTime? SessionDateTime = null
);

public record TicketGroupDto(
    string CustomerEmail,
    string ConferenceName,
    string PresentationTitle,
    int TicketCount
);

public record PurchaseTicketsRequest(
    int SessionId,
    int TicketCount,
    string ContingentType = "ONLINE"
);

public record PurchaseTicketsResponse(
    bool Success,
    string? Message,
    IEnumerable<TicketDto>? Tickets,
    Guid? CorrelationId
);

public record PurchaseStatusResponse(
    Guid CorrelationId,
    string Status,
    string? Message,
    IEnumerable<TicketDto>? Tickets
);

public record PendingPurchaseDto(
    Guid CorrelationId,
    string CustomerId,
    int SessionId,
    int TicketCount,
    string ContingentType,
    string Status,
    DateTime CreatedAt
);
