namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Services;

using System.Text.Json;
using Interfaces.Repositories;
using EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Interfaces.Services;

internal sealed class SignContractService(
    IContractsRepository repository,
    IOutboxWriter outboxWriter,
    ISagaStateRepository sagaStateRepository,
    TimeProvider timeProvider) : ISignContractService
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

        var payload = JsonSerializer.Serialize(new
        {
            @event = "ContractSigned",
            contractId = contract.Id,
            customerId = contract.CustomerId,
            signedAt = contract.SignedAt,
            expiringAt = contract.ExpiringAt
        });

        await outboxWriter.AddAsync("ContractSigned", payload, cancellationToken);
        await sagaStateRepository.CreateAsync(contract.Id, cancellationToken);

        await repository.CommitAsync(cancellationToken);
    }
}
