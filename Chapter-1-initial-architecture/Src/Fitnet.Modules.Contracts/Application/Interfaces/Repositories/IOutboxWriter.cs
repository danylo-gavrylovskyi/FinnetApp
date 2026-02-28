namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Application.Interfaces.Repositories;

internal interface IOutboxWriter
{
    Task AddAsync(string type, string payload, CancellationToken cancellationToken);
}
