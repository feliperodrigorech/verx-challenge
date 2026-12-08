using Domain.Models;
using Domain.Queues;
using Domain.Services;
using Infrastructure.Extensions;
using Infrastructure.Loggers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace Infrastructure.Queues;

public class BalanceSummaryQueue : BaseQueue, IBalanceSummaryQueue, IAsyncDisposable
{
    readonly ILogger<BalanceSummaryQueue> _logger;
    readonly IBalanceSummaryService _balanceSummaryService;

    IConnection? _connection;
    IChannel? _channel;

    public BalanceSummaryQueue(
        IConfiguration configuration,
        ILogger<BalanceSummaryQueue> logger,
        IBalanceSummaryService balanceSummaryService
    ) : base(configuration, logger)
    {
        _logger = logger;
        _balanceSummaryService = balanceSummaryService;
    }

    public async Task ReceiveAsync()
    {
        var factory = GetFactory();
        _connection = await factory.CreateConnectionAsync();
        _channel = await _connection.CreateChannelAsync();

        await _channel.QueueDeclareAsync(
            queue: ConstantsExtension.QueuesName.TRANSACTION_QUEUE,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?> { { "x-queue-type", "quorum" } });

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += ReceivedAsync;

        await _channel.BasicConsumeAsync(
            ConstantsExtension.QueuesName.TRANSACTION_QUEUE,
            autoAck: true,
            consumer: consumer
        );
    }

    private async Task ReceivedAsync(object sender, BasicDeliverEventArgs eventArgs)
    {
        var body = eventArgs.Body.ToArray();
        var message = Encoding.UTF8.GetString(body);

        var transaction = JsonConvert.DeserializeObject<TransactionModel>(message);

        if (transaction is null)
        {
            _logger.InvalidTransactionMessage();
            throw new InvalidOperationException("A transação para ser processada é inválida.");
        }

        if (transaction.Credit.HasValue)
        {
            await _balanceSummaryService.Proccess(transaction.Credit.Value);
            return;
        }

        if (transaction.Debit.HasValue)
        {
            await _balanceSummaryService.Proccess(-transaction.Debit.Value);
            return;
        }

        _logger.InvalidTransaction();
        throw new InvalidOperationException("A transação para ser processada não possui valores de Crédito ou Débito válidos.");
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
        {
            await _channel.CloseAsync();
            await _channel.DisposeAsync();
        }

        if (_connection is not null)
        {
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }
}