using Microsoft.Azure.Amqp.Framing;

namespace ProductConsumer.Bus.Models
{
    public record ProductAddedEvent(string messageId, string productId, string name, string description);
}
