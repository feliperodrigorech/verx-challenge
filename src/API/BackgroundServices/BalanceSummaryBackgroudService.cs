using Domain.Queues;

namespace API.BackgroundServices;

public class BalanceSummaryBackgroudService(
        IBalanceSummaryQueue _queue
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _queue.ReceiveAsync();
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
