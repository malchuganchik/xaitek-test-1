using ElectronicsStore.Domain.Entities;

namespace ElectronicsStore.Domain.Interfaces
{
    public interface IInventoryRepository
    {
        Task<IEnumerable<Inventory>> GetInventoryByBranchIdAsync(int branchId);
        Task<IEnumerable<Inventory>> GetAllInventoriesAsync();
        Task<Inventory> AddInventoryAsync(Inventory inventory);
        Task<Inventory> UpdateInventoryAsync(Inventory inventory);
        Task DeleteInventoryAsync(int branchId, int productId);
        Task<int> GetStockLevelAsync(int productId, int branchId);
    }
}
