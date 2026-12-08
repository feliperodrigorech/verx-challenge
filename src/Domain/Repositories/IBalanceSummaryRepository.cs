using Domain.Models;

namespace Domain.Repositories;

public interface IBalanceSummaryRepository
{
    Task InsertAsync(BalanceSummaryModel balanceSummary);
    Task UpdateAsync(BalanceSummaryModel balanceSummary);
    Task<BalanceSummaryModel?> FindByTransactionDateAsync(DateOnly transactionDate);
    Task<IEnumerable<BalanceSummaryModel>?> FindAsync();
}
