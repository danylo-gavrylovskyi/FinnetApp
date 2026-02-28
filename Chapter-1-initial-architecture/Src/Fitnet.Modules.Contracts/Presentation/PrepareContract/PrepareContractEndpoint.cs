namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Presentation.PrepareContract;

using Application.Interfaces.Services;
using Shared.Common.Validation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

internal static class PrepareContractEndpoint
{
    internal static void MapPrepareContract(this IEndpointRouteBuilder app) =>
        app.MapPost(ContractsApiPaths.Prepare, async (
            PrepareContractRequest request,
            IContractsService service,
            CancellationToken cancellationToken) =>
        {
            var id = await service.PrepareContractAsync(
                request.CustomerId,
                request.CustomerAge,
                request.CustomerHeight,
                request.PreparedAt,
                cancellationToken);

            return Results.Created($"/{ContractsApiPaths.Prepare}/{id}", id);
        })
            .ValidateRequest<PrepareContractRequest>()
        .WithSummary("Triggers preparation of a new contract for new or existing customer")
        .WithDescription("This endpoint is used to prepare a new contract for new and existing customers.")
        .Produces<string>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError);
}
