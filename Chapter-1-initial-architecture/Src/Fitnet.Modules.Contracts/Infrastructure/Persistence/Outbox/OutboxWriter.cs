namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Infrastructure.Persistence.Outbox;

using Application.Interfaces.Repositories;

internal sealed class OutboxWriter(ContractsPersistence context, TimeProvider timeProvider) : IOutboxWriter
{
    public async Task AddAsync(string type, string payload, CancellationToken cancellationToken)
    {
        var message = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = type,
            Payload = payload,
            CreatedAt = timeProvider.GetUtcNow()
        };

        await context.OutboxMessages.AddAsync(message, cancellationToken);
    }
}
