using ElectronicsStore.Domain.Common;
using ElectronicsStore.Domain.Entities;

namespace ElectronicsStore.Domain.Interfaces
{
    public interface ICatalogRepository
    {
        Task<IReadOnlyList<Category>> GetCategoryTreeAsync();
        Task<PagedResult<Product>> GetProductsByCategoryAsync(int categoryId, int pageNumber, int pageSize, bool includeChildCategories);
        Task<Catalog> GetCatalogAsync();
    }
}
