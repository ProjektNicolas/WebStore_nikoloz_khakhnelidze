using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace WebStore.Worker.BackgroundJobs;

public sealed class HangfireHostedService : IHostedService
{
    private readonly ILogger<HangfireHostedService> _logger;
    private BackgroundJobServer? _server;

    public HangfireHostedService(ILogger<HangfireHostedService> logger)
    {
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        GlobalConfiguration.Configuration.UseMemoryStorage();
        _server = new BackgroundJobServer();

        RecurringJob.AddOrUpdate(
            "webstore-heartbeat",
            () => HangfireJobs.WriteHeartbeat(),
            Cron.Minutely);

        BackgroundJob.Enqueue(() => HangfireJobs.WriteHeartbeat());

        _logger.LogInformation("Hangfire started. A simple heartbeat job will run every minute.");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _server?.Dispose();
        _logger.LogInformation("Hangfire stopped.");
        return Task.CompletedTask;
    }
}
