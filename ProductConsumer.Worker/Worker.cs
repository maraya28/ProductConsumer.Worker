using ProductConsumer.Bus;
using ProductConsumer.Bus.Models;
using ProductConsumer.Client;
using ProductConsumer.Infrastructure.Contracts;

namespace ProductConsumer.Worker
{
    public class Worker(ILogger<Worker> logger, IServiceProvider provider, ILatestProductRepository repository) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = provider.CreateScope();

                var erpClient = scope.ServiceProvider.GetRequiredService<IErpClient>();
                var publisher = scope.ServiceProvider.GetRequiredService<ServiceBusPublisher>();

                var lastId = await repository.GetLatestProductIdAsync();
                var products = await erpClient.GetLatestProducts(lastId);

                foreach (var p in products)
                {
                    var evt = new ProductAddedEvent(Guid.NewGuid().ToString(), p.Id, p.Name, p.Description);
                    await publisher.PublishAsync(evt);
                }

                var latestProduct = products.OrderByDescending(_ => _.Id).First();
                await repository.SetLatestProductIdAsync(latestProduct.Id);


                if (logger.IsEnabled(LogLevel.Information))
                {
                    logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
