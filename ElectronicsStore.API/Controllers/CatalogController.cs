using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicsStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogController : ControllerBase
    {
        private readonly CatalogService _catalogService;

        public CatalogController(CatalogService catalogService)
        {
            _catalogService = catalogService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<CatalogDto>> GetCatalog()
        {
            return Ok(await _catalogService.GetCatalogAsync());
        }

        [HttpGet("categories")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
        {
            return Ok(await _catalogService.GetCategoriesAsync());
        }

        [HttpGet("categories/{categoryId:int}/products")]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResponseDto<ProductDto>>> GetProductsByCategory(
            int categoryId,
            int page = 1,
            int pageSize = 10,
            bool includeChildCategories = true)
        {
            var products = await _catalogService.GetProductsByCategoryAsync(
                categoryId,
                page,
                pageSize,
                includeChildCategories);

            return Ok(products);
        }
    }
}
