namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Presentation;

internal static class ContractsApiPaths
{
    private const string ContractsRootApi = $"api/contracts";

    internal const string Prepare = ContractsRootApi;
    internal const string Sign = $"{ContractsRootApi}/{{id}}";
}
