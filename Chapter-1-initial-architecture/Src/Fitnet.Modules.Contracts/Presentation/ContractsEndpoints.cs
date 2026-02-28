namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Presentation;

using Microsoft.AspNetCore.Routing;
using PrepareContract;
using SignContract;

public static class ContractsEndpoints
{
    public static void MapContracts(this IEndpointRouteBuilder app)
    {
        app.MapPrepareContract();
        app.MapSignContract();
    }
}
