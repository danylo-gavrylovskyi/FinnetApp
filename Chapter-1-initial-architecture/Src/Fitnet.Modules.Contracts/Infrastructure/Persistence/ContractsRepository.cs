namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Infrastructure.Persistence;

using Application.Interfaces.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

internal sealed class ContractsRepository(ContractsPersistence context) : IContractsRepository
{
    public async Task<Contract?> GetPreviousForCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        await context.Contracts
            .OrderByDescending(contract => contract.PreparedAt)
            .SingleOrDefaultAsync(contract => contract.CustomerId == customerId, cancellationToken);

    public async Task<Contract?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        await context.Contracts.FindAsync([id], cancellationToken);

    public async Task AddAsync(Contract contract, CancellationToken cancellationToken) =>
        await context.Contracts.AddAsync(contract, cancellationToken);

    public async Task CommitAsync(CancellationToken cancellationToken) =>
        await context.SaveChangesAsync(cancellationToken);
}
