namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Infrastructure;

using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence;

public static class ContractsModule
{
    public static IServiceCollection AddContractsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabase(configuration);

        services.AddScoped<IContractsRepository, ContractsRepository>();

        services.AddScoped<PrepareContractService>();
        services.AddScoped<SignContractService>();

        services.AddScoped<IContractsService, ContractsService>();

        return services;
    }
}
