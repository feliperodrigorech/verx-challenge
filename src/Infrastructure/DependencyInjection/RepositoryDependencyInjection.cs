using Domain.Repositories;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

internal static class RepositoryDependencyInjection
{
    public static IServiceCollection AddRepository(this IServiceCollection services)
    {
        services.AddSingleton<ITransactionRepository, TransactionRepository>();
        services.AddSingleton<IBalanceSummaryRepository, BalanceSummaryRepository>();

        return services;
    }
}
