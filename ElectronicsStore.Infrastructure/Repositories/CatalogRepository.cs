using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ElectronicsStore.Domain.Common;
using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Interfaces;
using ElectronicsStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicsStore.Infrastructure.Repositories
{
    public class CatalogRepository : ICatalogRepository
    {
        private readonly ElectronicsStoreDbContext _context;

        public CatalogRepository(ElectronicsStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Category>> GetCategoryTreeAsync()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .ToListAsync();

            return BuildTree(categories, null);
        }

        public async Task<PagedResult<Product>> GetProductsByCategoryAsync(int categoryId, int pageNumber, int pageSize, bool includeChildCategories)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var categoryIds = includeChildCategories
                ? await GetCategoryAndChildrenIdsAsync(categoryId)
                : new List<int> { categoryId };

            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.PriceLists)
                .Where(p => categoryIds.Contains(p.CategoryId))
                .OrderBy(p => p.Id);

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Product>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<Catalog> GetCatalogAsync()
        {
            return new Catalog
            {
                Id = 1,
                Name = "Electronics Store Catalog",
                Categories = (await GetCategoryTreeAsync()).ToList()
            };
        }

        private static List<Category> BuildTree(List<Category> categories, int? parentId)
        {
            return categories
                .Where(c => c.ParentCategoryId == parentId)
                .OrderBy(c => c.Name)
                .Select(c => new Category
                {
                    Id = c.Id,
                    Name = c.Name,
                    ParentCategoryId = c.ParentCategoryId,
                    SubCategories = BuildTree(categories, c.Id)
                })
                .ToList();
        }

        private async Task<List<int>> GetCategoryAndChildrenIdsAsync(int categoryId)
        {
            var categories = await _context.Categories.AsNoTracking().ToListAsync();
            var ids = new List<int> { categoryId };
            AddChildren(categoryId);
            return ids;

            void AddChildren(int parentId)
            {
                foreach (var child in categories.Where(c => c.ParentCategoryId == parentId))
                {
                    ids.Add(child.Id);
                    AddChildren(child.Id);
                }
            }
        }
    }
}
