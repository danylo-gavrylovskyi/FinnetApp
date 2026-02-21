namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Services;

using Domain;
using Interfaces.Repositories;
using EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Interfaces.Services;

internal sealed class PrepareContractService(IContractsRepository repository): IPrepareContractService
{
    public async Task<Guid> PrepareAsync(Guid customerId, int age, int height, DateTimeOffset preparedAt,
        CancellationToken token)
    {
        var previousContract = await repository.GetPreviousForCustomerAsync(customerId, token);

        var contract = Contract.Prepare(
            customerId,
            age,
            height,
            preparedAt,
            previousContract?.IsSigned);
        
        await repository.AddAsync(contract, token);
        await repository.CommitAsync(token);

        return contract.Id;
    }
}
