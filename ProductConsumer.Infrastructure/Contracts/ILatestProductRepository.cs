namespace ProductConsumer.Infrastructure.Contracts
{
    public interface ILatestProductRepository
    {
        public Task<string> GetLatestProductIdAsync();

        public Task SetLatestProductIdAsync(string lastProductId);
    }
}
