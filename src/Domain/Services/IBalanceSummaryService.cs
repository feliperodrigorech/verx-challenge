using Domain.Models;

namespace Domain.Services;

public interface IBalanceSummaryService
{
    Task<IEnumerable<BalanceSummaryModel>?> FindBalanceSummary();
    Task Proccess(decimal balance);
}
