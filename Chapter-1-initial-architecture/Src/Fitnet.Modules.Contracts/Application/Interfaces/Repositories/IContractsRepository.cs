namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Interfaces.Repositories;

using Domain;

internal interface IContractsRepository
{
    Task<Contract?> GetPreviousForCustomerAsync(Guid customerId, CancellationToken cancellationToken);
    Task<Contract?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Contract contract, CancellationToken cancellationToken);
    Task CommitAsync(CancellationToken cancellationToken);
}
