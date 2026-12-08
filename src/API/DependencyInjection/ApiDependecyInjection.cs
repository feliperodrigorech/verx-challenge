using API.BackgroundServices;
using Domain.Queues;
using Infrastructure.Queues;

namespace API.DependencyInjection
{
    public static class ApiDependecyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddSingleton<IBalanceSummaryQueue, BalanceSummaryQueue>();
            services.AddHostedService<BalanceSummaryBackgroudService>();

            return services;
        }
    }
}
