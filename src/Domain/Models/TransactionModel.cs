namespace Domain.Models;

public class TransactionModel
{
    public long Id { get; set; }
    public decimal? Debit { get; set; }
    public decimal? Credit { get; set; }
    public DateTime CreatedDateTime { get; set; }
}
