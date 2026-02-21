namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Services;

using Interfaces.Services;

internal sealed class ContractsService(
    PrepareContractService prepareContractService,
    SignContractService signContractService) : IContractsService
{
    public Task<Guid> PrepareContractAsync(Guid customerId, int customerAge, int customerHeight, DateTimeOffset preparedAt, CancellationToken cancellationToken) =>
        prepareContractService.PrepareAsync(customerId, customerAge, customerHeight, preparedAt, cancellationToken);

    public Task SignContractAsync(Guid id, DateTimeOffset signedAt, CancellationToken cancellationToken) =>
        signContractService.SignAsync(id, signedAt, cancellationToken);
}
