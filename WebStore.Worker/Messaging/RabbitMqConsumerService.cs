using System.Text;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace WebStore.Worker.Messaging;

public sealed class RabbitMqConsumerService : BackgroundService
{
    private readonly RabbitMqOptions _options;
    private readonly ILogger<RabbitMqConsumerService> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    public RabbitMqConsumerService(IOptions<RabbitMqOptions> options, ILogger<RabbitMqConsumerService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("RabbitMQ consumer is disabled.");
            return Task.CompletedTask;
        }

        try
        {
            var factory = new ConnectionFactory
            {
                HostName = _options.HostName,
                Port = _options.Port,
                UserName = _options.UserName,
                Password = _options.Password
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.QueueDeclare(
                queue: _options.QueueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += (_, args) =>
            {
                var message = Encoding.UTF8.GetString(args.Body.ToArray());
                _logger.LogInformation("Received RabbitMQ message: {Message}", message);
            };

            _channel.BasicConsume(
                queue: _options.QueueName,
                autoAck: true,
                consumer: consumer);

            _logger.LogInformation("RabbitMQ consumer is listening on queue {QueueName}.", _options.QueueName);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                "RabbitMQ consumer skipped because {HostName}:{Port} is not reachable. Details: {Message}",
                _options.HostName,
                _options.Port,
                ex.Message);
        }

        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();

        base.Dispose();
    }
}
