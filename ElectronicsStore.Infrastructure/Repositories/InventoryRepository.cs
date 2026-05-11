using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Interfaces;
using ElectronicsStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ElectronicsStore.Infrastructure.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly ElectronicsStoreDbContext _context;

        public InventoryRepository(ElectronicsStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Inventory>> GetInventoryByBranchIdAsync(int branchId)
        {
            return await _context.Inventories
                .Include(i => i.Product)
                .Include(i => i.Branch)
                .Where(i => i.BranchId == branchId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inventory>> GetAllInventoriesAsync()
        {
            return await _context.Inventories
                .Include(i => i.Product)
                .Include(i => i.Branch)
                .ToListAsync();
        }

        public async Task<Inventory> AddInventoryAsync(Inventory inventory)
        {
            var existingInventory = await _context.Inventories
                .FirstOrDefaultAsync(i => i.BranchId == inventory.BranchId && i.ProductId == inventory.ProductId);

            if (existingInventory != null)
            {
                existingInventory.Quantity = inventory.Quantity;
            }
            else
            {
                await _context.Inventories.AddAsync(inventory);
            }

            await _context.SaveChangesAsync();

            return await _context.Inventories
                .Include(i => i.Branch)
                .Include(i => i.Product)
                .FirstAsync(i => i.BranchId == inventory.BranchId && i.ProductId == inventory.ProductId);
        }

        public async Task<Inventory> UpdateInventoryAsync(Inventory inventory)
        {
            var existingInventory = await _context.Inventories
                .FirstOrDefaultAsync(i => i.BranchId == inventory.BranchId && i.ProductId == inventory.ProductId);

            if (existingInventory != null)
            {
                existingInventory.Quantity = inventory.Quantity;
            }
            else
            {
                await _context.Inventories.AddAsync(inventory);
            }

            await _context.SaveChangesAsync();

            return await _context.Inventories
                .Include(i => i.Branch)
                .Include(i => i.Product)
                .FirstAsync(i => i.BranchId == inventory.BranchId && i.ProductId == inventory.ProductId);
        }

        public async Task DeleteInventoryAsync(int branchId, int productId)
        {
            var inventory = await _context.Inventories.FindAsync(branchId, productId);
            if (inventory != null)
            {
                _context.Inventories.Remove(inventory);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetStockLevelAsync(int productId, int branchId)
        {
            var inventory = await _context.Inventories
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.ProductId == productId && i.BranchId == branchId);

            return inventory?.Quantity ?? 0;
        }
    }
}
