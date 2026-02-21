namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Interfaces.Services;

public interface IContractsService
{
    Task<Guid> PrepareContractAsync(Guid customerId, int customerAge, int customerHeight, DateTimeOffset preparedAt, CancellationToken cancellationToken);
    
    Task SignContractAsync(Guid id, DateTimeOffset signedAt, CancellationToken cancellationToken);
}
