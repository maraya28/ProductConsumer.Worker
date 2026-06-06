using Microsoft.Extensions.DependencyInjection;
using ProductConsumer.Infrastructure.Contracts;
using ProductConsumer.Infrastructure.Implementations;

namespace ProductConsumer.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddSingleton<ILatestProductRepository, LatestProductRepository>();
            return services;
        }
    }
}
