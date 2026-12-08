using Application.Loggers;
using Domain.Models;
using Domain.Queues;
using Domain.Repositories;
using Domain.Services;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class TransactionService(
        ILogger<TransactionService> _logger,
        ITransactionRepository _transactionRepository,
        ITransactionQueue _transactionQueue
    ) : ITransactionService
    {
        public async Task InsertDebitAsync(decimal debit)
        {
            if (debit < 0)
            {
                _logger.NonNegativeValue("Débito", debit);
                throw new ArgumentException($"O valor de Débito não pode ser negativo: {debit}");
            }

            try
            {
                var transaction = new TransactionModel
                {
                    Debit = debit,
                    CreatedDateTime = DateTime.Now
                };

                transaction.Id = await _transactionRepository.InsertAsync(transaction);

                await _transactionQueue.PublishAsync(transaction);
            }
            catch (Exception ex)
            {
                _logger.InsertTransactionError("Débito", ex);
                throw new Exception("Erro ao inserir transação de débito", ex);
            }
        }

        public async Task InsertCreditAsync(decimal credit)
        {
            if (credit < 0)
            {
                _logger.NonNegativeValue("Crédito", credit);
                throw new ArgumentException($"O valor de Crédito não pode ser negativo: {credit}");
            }

            try
            {
                var transaction = new TransactionModel
                {
                    Credit = credit,
                    CreatedDateTime = DateTime.Now
                };

                transaction.Id = await _transactionRepository.InsertAsync(transaction);

                await _transactionQueue.PublishAsync(transaction);
            }
            catch (Exception ex)
            {
                _logger.InsertTransactionError("Crédito", ex);
                throw new Exception("Erro ao inserir transação de Crédito", ex);
            }
        }
    }
}
