namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Interfaces.Services;

public interface ISignContractService
{
    Task SignAsync(Guid id, DateTimeOffset signedAt, CancellationToken cancellationToken);
}
