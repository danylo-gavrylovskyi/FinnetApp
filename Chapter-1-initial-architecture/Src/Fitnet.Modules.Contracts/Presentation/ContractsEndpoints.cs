namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Presentation;

using Microsoft.AspNetCore.Routing;

internal static class ContractsEndpoints
{
    internal static void MapContracts(this IEndpointRouteBuilder app)
    {
        app.MapPrepareContract();
        app.MapSignContract();
    }
}
