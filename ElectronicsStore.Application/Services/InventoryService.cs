using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Interfaces;

namespace ElectronicsStore.Application.Services
{
    public class InventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;

        public InventoryService(IInventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        public async Task<IEnumerable<InventoryDto>> GetInventoryByBranchAsync(int branchId)
        {
            var inventory = await _inventoryRepository.GetInventoryByBranchIdAsync(branchId);
            return inventory.Select(MapToDto);
        }

        public async Task<InventoryDto> CreateInventoryAsync(InventoryDto inventoryDto)
        {
            var inventory = await _inventoryRepository.AddInventoryAsync(MapToEntity(inventoryDto));
            return MapToDto(inventory);
        }

        public async Task<InventoryDto> UpdateInventoryAsync(InventoryDto inventoryDto)
        {
            var inventory = await _inventoryRepository.UpdateInventoryAsync(MapToEntity(inventoryDto));
            return MapToDto(inventory);
        }

        public async Task<int> CheckStockLevelAsync(int productId, int branchId)
        {
            return await _inventoryRepository.GetStockLevelAsync(productId, branchId);
        }

        private static InventoryDto MapToDto(Inventory inventory)
        {
            return new InventoryDto
            {
                BranchId = inventory.BranchId,
                BranchName = inventory.Branch?.Name,
                ProductId = inventory.ProductId,
                ProductName = inventory.Product?.Name,
                Quantity = inventory.Quantity
            };
        }

        private static Inventory MapToEntity(InventoryDto inventoryDto)
        {
            return new Inventory
            {
                BranchId = inventoryDto.BranchId,
                ProductId = inventoryDto.ProductId,
                Quantity = inventoryDto.Quantity
            };
        }
    }
}
