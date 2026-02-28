namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Infrastructure;

using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using Persistence.Contracts;
using Persistence.Outbox;
using Persistence.Saga;
using Shared.Common.Validation;

public static class ContractsModule
{
    public static IServiceCollection AddContractsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabase(configuration);
        services.AddRequestsValidations(typeof(ContractsModule).Assembly);

        services.AddScoped<IContractsRepository, ContractsRepository>();
        services.AddScoped<IOutboxWriter, OutboxWriter>();
        services.AddScoped<ISagaStateRepository, SagaStateRepository>();

        services.AddScoped<PrepareContractService>();
        services.AddScoped<SignContractService>();

        services.AddScoped<IContractsService, ContractsService>();

        services.AddHostedService<OutboxProcessor>();

        return services;
    }

    public static IApplicationBuilder UseContractsModule(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.UseDatabase();

        return applicationBuilder;
    }
}
