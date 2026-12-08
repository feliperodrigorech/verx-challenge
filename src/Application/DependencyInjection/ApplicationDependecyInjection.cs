using Application.Services;
using Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application.DependencyInjection;

public static class ApplicationDependecyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<ITransactionService, TransactionService>();
        services.AddSingleton<IBalanceSummaryService, BalanceSummaryService>();

        return services;
    }
}
