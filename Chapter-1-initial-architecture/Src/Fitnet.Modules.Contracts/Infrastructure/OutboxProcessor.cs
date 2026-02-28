namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Infrastructure;

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Persistence;
using Persistence.Saga;

internal sealed class OutboxProcessor(IServiceScopeFactory scopeFactory, ILogger<OutboxProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ContractsPersistence>();
            var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();

            var messages = await context.OutboxMessages
                .Where(m => m.ProcessedAt == null)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync(stoppingToken);

            foreach (var message in messages)
            {
                logger.LogInformation("Processing outbox message {MessageId}: {Type}", message.Id, message.Type);

                if (message.Type == "ContractSigned")
                {
                    var payload = JsonSerializer.Deserialize<JsonElement>(message.Payload);
                    var contractId = payload.GetProperty("contractId").GetGuid();

                    var saga = await context.ContractSigningSagas
                        .SingleOrDefaultAsync(s => s.CorrelationId == contractId, stoppingToken);

                    if (saga is not null && saga.Status != SagaStatus.Completed)
                    {
                        saga.Status = SagaStatus.Completed;
                        saga.UpdatedAt = timeProvider.GetUtcNow();
                    }
                }

                message.ProcessedAt = timeProvider.GetUtcNow();
                await context.SaveChangesAsync(stoppingToken);
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
