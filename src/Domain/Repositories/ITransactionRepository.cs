using Domain.Models;

namespace Domain.Repositories;

public interface ITransactionRepository
{
    Task<long> InsertAsync(TransactionModel transaction);
}
