using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Interfaces;
using ElectronicsStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicsStore.Infrastructure.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly ElectronicsStoreDbContext _context;
        private readonly ICartRepository _cartRepository;

        public CartItemRepository(ElectronicsStoreDbContext context, ICartRepository cartRepository)
        {
            _context = context;
            _cartRepository = cartRepository;
        }

        public async Task<CartItem> AddItemAsync(int userId, int productId, int quantity, decimal unitPrice)
        {
            var cart = await _cartRepository.GetUserCartAsync(userId);
            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(item => item.CartId == cart.Id && item.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UnitPrice = unitPrice;
                await _context.SaveChangesAsync();
                return existingItem;
            }

            var item = new CartItem
            {
                CartId = cart.Id,
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = unitPrice
            };

            await _context.CartItems.AddAsync(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<CartItem?> UpdateQuantityAsync(int userId, int itemId, int quantity)
        {
            var item = await GetOwnedItemAsync(userId, itemId);

            if (item == null)
            {
                return null;
            }

            item.Quantity = quantity;
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> RemoveItemAsync(int userId, int itemId)
        {
            var item = await GetOwnedItemAsync(userId, itemId);

            if (item == null)
            {
                return false;
            }

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<CartItem?> GetOwnedItemAsync(int userId, int itemId)
        {
            return await _context.CartItems
                .Include(item => item.Cart)
                .FirstOrDefaultAsync(item => item.Id == itemId && item.Cart != null && item.Cart.UserId == userId);
        }
    }
}
