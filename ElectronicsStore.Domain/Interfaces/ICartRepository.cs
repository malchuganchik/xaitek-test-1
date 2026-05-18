using ElectronicsStore.Domain.Entities;

namespace ElectronicsStore.Domain.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart> GetUserCartAsync(int userId);
        Task ClearCartAsync(int userId);
        Task<decimal> GetCartTotalAsync(int userId);
    }
}
