using Domain.Models;
using Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories
{
    public class BalanceSummaryRepository : SqlServerRepository, IBalanceSummaryRepository
    {
        public BalanceSummaryRepository(
            IConfiguration _configuration,
            ILogger<BalanceSummaryRepository> _logger
        ) : base(_configuration.GetConnectionString("SqlServerConnection"), _logger)
        {
        }

        public async Task<IEnumerable<BalanceSummaryModel>?> FindAsync()
        {
            return await FindAsync<BalanceSummaryModel>(
                """
                SELECT * 
                FROM BalanceSummary 
                """
            );
        }

        public async Task<BalanceSummaryModel?> FindByTransactionDateAsync(DateOnly transactionDate)
        {
            return await FindFirstOrDefaultAsync<BalanceSummaryModel>(
                """
                SELECT * 
                FROM BalanceSummary 
                WHERE TransactionDate = @TransactionDate
                """,
                new
                {
                    TransactionDate = transactionDate
                }
            );
        }

        public async Task InsertAsync(BalanceSummaryModel balanceSummary)
        {
            await InsertAsync(
                """
                INSERT INTO BalanceSummary (Balance, TransactionDate, ModifiedDateTime)
                OUTPUT INSERTED.Id
                VALUES (@Balance, @TransactionDate, @ModifiedDateTime)
                """,
                balanceSummary
            );
        }

        public async Task UpdateAsync(BalanceSummaryModel balanceSummary)
        {
            await ExecuteAsync(
                """
                UPDATE BalanceSummary 
                SET Balance = @Balance, ModifiedDateTime = @ModifiedDateTime 
                WHERE Id = @Id
                """,
                balanceSummary
            );
        }
    }
}
