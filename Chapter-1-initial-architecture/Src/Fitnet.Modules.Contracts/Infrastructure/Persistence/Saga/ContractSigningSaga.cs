namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Infrastructure.Persistence.Saga;

internal sealed class ContractSigningSaga
{
    public Guid SagaId { get; init; }
    public Guid CorrelationId { get; init; }
    public SagaStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; set; }
}
