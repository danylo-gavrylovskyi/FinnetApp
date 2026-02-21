namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Presentation;

using Application.Interfaces.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

internal static class SignContractEndpoint
{
    internal static void MapSignContract(this IEndpointRouteBuilder app) => 
        app.MapPatch(ContractsApiPaths.Sign, async (
                Guid id, 
                SignContractRequest request,
                IContractsService contractsService,
                CancellationToken cancellationToken) =>
            {
                await contractsService.SignContractAsync(id, request.SignedAt, cancellationToken);

                return Results.NoContent();
            })
            .ValidateRequest<SignContractRequest>()
            .WithSummary("Signs prepared contract")
            .WithDescription("This endpoint is used to sign prepared contract by customer.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status500InternalServerError);
}
