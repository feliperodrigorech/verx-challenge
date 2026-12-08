using Infrastructure.Loggers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace Infrastructure.Queues;

public class BaseQueue(
    IConfiguration _configuration,
    ILogger _logger
)
{
    public ConnectionFactory GetFactory()
    {
        var hostName = _configuration["RabbitMQ:HostName"];
        if (string.IsNullOrEmpty(hostName))
        {
            _logger.StringEmptyHostNameQueue();
            throw new InvalidOperationException("RabbitMQ host name is not configured.");
        }

        var userName = _configuration["RabbitMQ:User"];
        if (string.IsNullOrEmpty(userName))
        {
            _logger.StringEmptyUserNameQueue();
            throw new InvalidOperationException("RabbitMQ user name is not configured.");
        }

        var password = _configuration["RabbitMQ:Password"];
        if (string.IsNullOrEmpty(password))
        {
            _logger.StringEmptyPasswordQueue();
            throw new InvalidOperationException("RabbitMQ password is not configured.");
        }

        return new ConnectionFactory
        {
            HostName = hostName,
            Port = 5672,
            UserName = userName,
            Password = password,
            VirtualHost = "/"
        };
    }
}