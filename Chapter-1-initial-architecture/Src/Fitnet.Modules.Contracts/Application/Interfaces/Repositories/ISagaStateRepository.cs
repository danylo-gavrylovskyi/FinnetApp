namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Interfaces.Repositories;

internal interface ISagaStateRepository
{
    Task CreateAsync(Guid correlationId, CancellationToken cancellationToken);
}
