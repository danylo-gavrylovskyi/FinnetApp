namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Presentation.PrepareContract;

public sealed record PrepareContractRequest(Guid CustomerId, int CustomerAge, int CustomerHeight, DateTimeOffset PreparedAt);
