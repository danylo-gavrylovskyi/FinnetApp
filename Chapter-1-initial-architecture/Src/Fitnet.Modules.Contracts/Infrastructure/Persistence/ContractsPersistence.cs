namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Infrastructure.Persistence;

using Contracts;
using Domain;
using Microsoft.EntityFrameworkCore;
using Outbox;
using Saga;

internal sealed class ContractsPersistence(DbContextOptions<ContractsPersistence> options) : DbContext(options)
{
    private const string Schema = "Contracts";

    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<ContractSigningSaga> ContractSigningSagas => Set<ContractSigningSaga>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfiguration(new ContractEntityConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageEntityConfiguration());
        modelBuilder.ApplyConfiguration(new ContractSigningSagaEntityConfiguration());
    }
}
