using ProductConsumer.Client.Models;
using Refit;

namespace ProductConsumer.Client
{
    public interface IErpClient
    {
        [Get("/erp/latestProducts")]
        Task<IEnumerable<ErpProductDto>> GetLatestProducts(string lastId);
    }
}
