namespace Domain.Models;

public class BalanceSummaryModel
{
    public long Id { get; set; }
    public decimal Balance { get; set; }
    public DateOnly TransactionDate { get; set; }
    public DateTime ModifiedDateTime { get; set; }
}
