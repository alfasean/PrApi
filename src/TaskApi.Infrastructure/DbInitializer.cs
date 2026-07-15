using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace TaskApi.Infrastructure;

public class DbInitializer<TDbContext>(
    ILogger<DbInitializer<TDbContext>> logger,
    IServiceProvider serviceProvider
) : IHostedService where TDbContext : DbContext
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = serviceProvider.CreateAsyncScope();

        var context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        var strategy = context.Database.CreateExecutionStrategy();
        logger.LogInformation("Running migrations for {Context}", nameof(TDbContext));
        await strategy.ExecuteAsync(async () =>
            await context.Database.MigrateAsync(cancellationToken: cancellationToken));
        await context.Database.MigrateAsync(cancellationToken: cancellationToken);
        logger.LogInformation("Migrations applied successfully");
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}