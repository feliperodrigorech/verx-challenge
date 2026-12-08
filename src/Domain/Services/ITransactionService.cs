namespace Domain.Services;

public interface ITransactionService
{
    Task InsertDebitAsync(decimal debit);
    Task InsertCreditAsync(decimal credit);
}
