namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Interfaces.Services;

public interface IPrepareContractService
{
    Task<Guid> PrepareAsync(Guid customerId, int age, int height, DateTimeOffset preparedAt, CancellationToken token);
}
