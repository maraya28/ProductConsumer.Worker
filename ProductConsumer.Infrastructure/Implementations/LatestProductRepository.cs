using ProductConsumer.Infrastructure.Contracts;

namespace ProductConsumer.Infrastructure.Implementations
{
    public class LatestProductRepository : ILatestProductRepository
    {
        public async Task<string> GetLatestProductIdAsync()
        {
            return await Task.FromResult("cat-60");
        }

        public async Task SetLatestProductIdAsync(string lastProductId)
        {
            await Task.CompletedTask;
        }
    }
}
