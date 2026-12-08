using Domain.Models;

namespace Domain.Queues;

public interface ITransactionQueue
{
    Task PublishAsync(TransactionModel transaction);
}
