using Domain.Queues;
using Infrastructure.Queues;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

internal static class QueueDependencyInjection
{
    public static IServiceCollection AddQueue(this IServiceCollection services)
    {
        services.AddSingleton<ITransactionQueue, TransactionQueue>();
        services.AddSingleton<IBalanceSummaryQueue, BalanceSummaryQueue>();

        return services;
    }
}