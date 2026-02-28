namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Infrastructure.Persistence.Saga;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal sealed class ContractSigningSagaEntityConfiguration : IEntityTypeConfiguration<ContractSigningSaga>
{
    public void Configure(EntityTypeBuilder<ContractSigningSaga> builder)
    {
        builder.ToTable("ContractSigningSagas");
        builder.HasKey(s => s.SagaId);
        builder.HasIndex(s => s.CorrelationId).IsUnique();
        builder.Property(s => s.CorrelationId).IsRequired();
        builder.Property(s => s.Status).IsRequired().HasConversion<string>().HasMaxLength(32);
        builder.Property(s => s.CreatedAt).IsRequired();
        builder.Property(s => s.UpdatedAt).IsRequired();
    }
}
