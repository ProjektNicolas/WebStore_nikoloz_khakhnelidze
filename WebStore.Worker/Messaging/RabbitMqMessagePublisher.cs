using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace WebStore.Worker.Messaging;

public sealed class RabbitMqMessagePublisher
{
    private readonly RabbitMqOptions _options;
    private readonly ILogger<RabbitMqMessagePublisher> _logger;

    public RabbitMqMessagePublisher(IOptions<RabbitMqOptions> options, ILogger<RabbitMqMessagePublisher> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public void Publish(string message)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("RabbitMQ is disabled. Message was not published: {Message}", message);
            return;
        }

        try
        {
            using var connection = CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: _options.QueueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var body = Encoding.UTF8.GetBytes(message);

            channel.BasicPublish(
                exchange: string.Empty,
                routingKey: _options.QueueName,
                basicProperties: null,
                body: body);

            _logger.LogInformation("Published RabbitMQ message: {Message}", message);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                "RabbitMQ publish skipped because {HostName}:{Port} is not reachable. Details: {Message}",
                _options.HostName,
                _options.Port,
                ex.Message);
        }
    }

    private IConnection CreateConnection()
    {
        var factory = new ConnectionFactory
        {
            HostName = _options.HostName,
            Port = _options.Port,
            UserName = _options.UserName,
            Password = _options.Password
        };

        return factory.CreateConnection();
    }
}
