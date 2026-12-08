using Application.Loggers;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class BalanceSummaryService(
    ILogger<BalanceSummaryService> _logger,
    IBalanceSummaryRepository _balanceSummaryRepository
): IBalanceSummaryService
{
    public async Task<IEnumerable<BalanceSummaryModel>?> FindBalanceSummary()
    {
        return await _balanceSummaryRepository.FindAsync();
    }

    public async Task Proccess(decimal balance)
    {
        try
        {
            var balanceSummary = await _balanceSummaryRepository.FindByTransactionDateAsync(DateOnly.FromDateTime(DateTime.Now));

            if (balanceSummary is null)
            {
                await _balanceSummaryRepository.InsertAsync(new BalanceSummaryModel
                {
                    Balance = balance,
                    TransactionDate = DateOnly.FromDateTime(DateTime.Now),
                    ModifiedDateTime = DateTime.Now,
                });

                return;
            }

            balanceSummary.Balance += balance;
            balanceSummary.ModifiedDateTime = DateTime.Now;
            await _balanceSummaryRepository.UpdateAsync(balanceSummary);
        }
        catch (Exception ex)
        {
            _logger.InsertOrUpdateBalanceSummaryError(ex);
            throw new Exception("Erro ao inserir ou atualizar o resumo de saldo", ex);
        }
    }
}
