using ElectronicsStore.Domain.Common;
using ElectronicsStore.Domain.Entities;

namespace ElectronicsStore.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<Product> GetProductByIdAsync(int id);
        Task<PagedResult<Product>> GetAllProductsAsync(int pageNumber, int pageSize);
        Task<PagedResult<Product>> GetProductsByCategoryIdAsync(int categoryId, int pageNumber, int pageSize);
        Task<Product> AddProductAsync(Product product);
        Task<Product> UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        Task<IEnumerable<PriceList>> GetPriceListAsync(int productId);
    }
}
