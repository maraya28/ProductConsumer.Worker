namespace ProductConsumer.Bus.Models
{
    public record ProductUpdatedEvent(string Id, string Name, string Description);
}
