using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace WebStore.Worker.Messaging;

public sealed class StartupMessageService : IHostedService
{
    private readonly RabbitMqMessagePublisher _publisher;
    private readonly ILogger<StartupMessageService> _logger;

    public StartupMessageService(RabbitMqMessagePublisher publisher, ILogger<StartupMessageService> logger)
    {
        _publisher = publisher;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var message = $"WebStore worker started at {DateTime.UtcNow:O}";
        _publisher.Publish(message);
        _logger.LogInformation("Startup message job completed.");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
