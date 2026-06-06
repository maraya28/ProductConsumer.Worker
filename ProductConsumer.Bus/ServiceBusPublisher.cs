using Azure.Messaging.ServiceBus;
using ProductConsumer.Bus.Models;
using System.Text.Json;

namespace ProductConsumer.Bus
{
    public class ServiceBusPublisher
    {
        private readonly ServiceBusSender _sender;

        public ServiceBusPublisher(ServiceBusClient client)
        {
            _sender = client.CreateSender("products-queue");
        }

        public async Task PublishAsync(ProductUpdatedEvent evt)
        {
            var json = JsonSerializer.Serialize(evt);
            var message = new ServiceBusMessage(json)
            {
                MessageId = evt.Id,
                Subject = "ProductsUpdated"
            };

            await _sender.SendMessageAsync(message);
        }
    }
}
