namespace Domain.Queues;

public interface IBalanceSummaryQueue
{
    Task ReceiveAsync();
}
