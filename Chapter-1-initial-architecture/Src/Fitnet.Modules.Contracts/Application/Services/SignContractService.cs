namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Services;

using Events;
using Interfaces.Repositories;
using EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Interfaces.Services;
using EvolutionaryArchitecture.Shared.Common.Events.EventBus;

internal sealed class SignContractService(IContractsRepository repository, IEventBus eventBus, TimeProvider timeProvider): ISignContractService
{
    public async Task SignAsync(Guid id, DateTimeOffset signedAt, CancellationToken cancellationToken)
    {
        var contract = await repository.GetByIdAsync(id, cancellationToken);

        if (contract is null)
        {
            throw new KeyNotFoundException("Contract not found");
        }

        var dateNow = timeProvider.GetUtcNow();
        contract.Sign(signedAt, dateNow);
        await repository.CommitAsync(cancellationToken);

        var @event = ContractSignedEvent.Create(
            contract.Id,
            contract.CustomerId,
            contract.SignedAt!.Value,
            contract.ExpiringAt!.Value,
            timeProvider.GetUtcNow());
        await eventBus.PublishAsync(@event, cancellationToken);
    }
}
