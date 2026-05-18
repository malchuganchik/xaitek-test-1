using ElectronicsStore.Domain.Entities;

namespace ElectronicsStore.Domain.Interfaces
{
    public interface ICartItemRepository
    {
        Task<CartItem> AddItemAsync(int userId, int productId, int quantity, decimal unitPrice);
        Task<CartItem?> UpdateQuantityAsync(int userId, int itemId, int quantity);
        Task<bool> RemoveItemAsync(int userId, int itemId);
    }
}
