using Domain.Models;
using Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories
{
    public class TransactionRepository : SqlServerRepository, ITransactionRepository
    {
        public TransactionRepository(
            IConfiguration _configuration,
            ILogger<BalanceSummaryRepository> _logger
        ) : base(_configuration.GetConnectionString("SqlServerConnection"), _logger)
        {
        }

        public async Task<long> InsertAsync(TransactionModel transaction)
        {
            return await InsertAsync(
                """
                INSERT INTO Transactions (Debit, Credit, CreatedDateTime)
                OUTPUT INSERTED.Id
                VALUES (@Debit, @Credit, @CreatedDateTime)
                """,
                transaction
            );
        }
    }
}
