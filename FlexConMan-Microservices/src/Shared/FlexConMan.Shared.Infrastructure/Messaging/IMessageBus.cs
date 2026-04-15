using FlexConMan.Shared.Contracts.Events;

namespace FlexConMan.Shared.Infrastructure.Messaging;

public interface IMessageBus
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
        where T : IntegrationEvent;

    Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken = default)
        where T : IntegrationEvent;
}
