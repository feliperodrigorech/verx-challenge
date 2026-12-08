using Domain.Models;
using Domain.Queues;
using Infrastructure.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace Infrastructure.Queues;

public class TransactionQueue : BaseQueue, ITransactionQueue
{
    public TransactionQueue(
        IConfiguration _configuration,
        ILogger<TransactionQueue> _logger
    ) : base(_configuration, _logger)
    {
    }

    public async Task PublishAsync(TransactionModel transaction)
    {
        var factory = GetFactory();
        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: ConstantsExtension.QueuesName.TRANSACTION_QUEUE,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?> { { "x-queue-type", "quorum" } }
        );

        var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(transaction));
        await channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: ConstantsExtension.QueuesName.TRANSACTION_QUEUE,
            body: body
        );
    }
}
