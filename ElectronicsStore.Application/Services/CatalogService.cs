using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Domain.Common;
using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Interfaces;

namespace ElectronicsStore.Application.Services
{
    public class CatalogService
    {
        private readonly ICatalogRepository _catalogRepository;

        public CatalogService(ICatalogRepository catalogRepository)
        {
            _catalogRepository = catalogRepository;
        }

        public async Task<CatalogDto> GetCatalogAsync()
        {
            var catalog = await _catalogRepository.GetCatalogAsync();
            return new CatalogDto
            {
                Id = catalog.Id,
                Name = catalog.Name,
                Categories = MapToCategoryDto(catalog.Categories)
            };
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _catalogRepository.GetCategoryTreeAsync();
            return MapToCategoryDto(categories);
        }

        public async Task<PagedResponseDto<ProductDto>> GetProductsByCategoryAsync(
            int categoryId,
            int pageNumber,
            int pageSize,
            bool includeChildCategories = true)
        {
            var products = await _catalogRepository.GetProductsByCategoryAsync(
                categoryId,
                pageNumber,
                pageSize,
                includeChildCategories);

            return MapToPagedDto(products);
        }

        private static List<CategoryDto> MapToCategoryDto(IEnumerable<Category> categories)
        {
            return categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                ParentCategoryId = c.ParentCategoryId,
                SubCategories = MapToCategoryDto(c.SubCategories)
            }).ToList();
        }

        private static PagedResponseDto<ProductDto> MapToPagedDto(PagedResult<Product> products)
        {
            return new PagedResponseDto<ProductDto>
            {
                Items = MapToProductDto(products.Items),
                PageNumber = products.PageNumber,
                PageSize = products.PageSize,
                TotalCount = products.TotalCount,
                TotalPages = products.TotalPages
            };
        }

        private static List<ProductDto> MapToProductDto(IEnumerable<Product> products)
        {
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name,
                PriceDate = p.PriceLists
                    .OrderByDescending(price => price.EffectiveDate)
                    .FirstOrDefault()?.EffectiveDate
            }).ToList();
        }
    }
}
