using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace ProductConsumer.Client.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddWebClients(this IServiceCollection services)
        {
            services.AddRefitClient<IErpClient>()
           .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://erp.com"));
            return services;
        }
    }
}
