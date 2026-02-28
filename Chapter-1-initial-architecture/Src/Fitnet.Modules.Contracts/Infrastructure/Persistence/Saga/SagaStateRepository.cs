namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Infrastructure.Persistence.Saga;

using Application.Interfaces.Repositories;

internal sealed class SagaStateRepository(ContractsPersistence context, TimeProvider timeProvider) : ISagaStateRepository
{
    public async Task CreateAsync(Guid correlationId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var saga = new ContractSigningSaga
        {
            SagaId = Guid.NewGuid(),
            CorrelationId = correlationId,
            Status = SagaStatus.Started,
            CreatedAt = now,
            UpdatedAt = now
        };

        await context.ContractSigningSagas.AddAsync(saga, cancellationToken);
    }
}
