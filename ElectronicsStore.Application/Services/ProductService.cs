using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Interfaces;

namespace ElectronicsStore.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<PagedResponseDto<ProductDto>> GetProductsAsync(int pageNumber, int pageSize)
        {
            var products = await _productRepository.GetAllProductsAsync(pageNumber, pageSize);
            return new PagedResponseDto<ProductDto>
            {
                Items = products.Items.Select(MapToDto).ToList(),
                PageNumber = products.PageNumber,
                PageSize = products.PageSize,
                TotalCount = products.TotalCount,
                TotalPages = products.TotalPages
            };
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);
            return product == null ? null : MapToDto(product);
        }

        public async Task<ProductDto> CreateProductAsync(ProductDto productDto)
        {
            var created = await _productRepository.AddProductAsync(MapToEntity(productDto));
            return MapToDto(created);
        }

        public async Task<ProductDto> UpdateProductAsync(ProductDto productDto)
        {
            var updated = await _productRepository.UpdateProductAsync(MapToEntity(productDto));
            return MapToDto(updated);
        }

        public async Task DeleteProductAsync(int id)
        {
            await _productRepository.DeleteProductAsync(id);
        }

        public async Task<IEnumerable<PriceListDto>> GetPriceListAsync(int productId)
        {
            var prices = await _productRepository.GetPriceListAsync(productId);
            return prices.Select(price => new PriceListDto
            {
                Id = price.Id,
                ProductId = price.ProductId,
                Price = price.Price,
                EffectiveDate = price.EffectiveDate,
                EndDate = price.EndDate
            });
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name,
                PriceDate = product.PriceLists
                    .OrderByDescending(price => price.EffectiveDate)
                    .FirstOrDefault()?.EffectiveDate
            };
        }

        private static Product MapToEntity(ProductDto productDto)
        {
            return new Product
            {
                Id = productDto.Id,
                Name = productDto.Name,
                Price = productDto.Price,
                CategoryId = productDto.CategoryId
            };
        }
    }
}
