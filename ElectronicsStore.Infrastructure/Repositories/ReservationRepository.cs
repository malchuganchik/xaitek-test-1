using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Interfaces;
using ElectronicsStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicsStore.Infrastructure.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly ElectronicsStoreDbContext _context;

        public ReservationRepository(ElectronicsStoreDbContext context)
        {
            _context = context;
        }

        public async Task<Reservation> CreateFromCartAsync(int userId, Cart cart)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var trackedCart = await _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(item => item.Product)
                .FirstAsync(c => c.Id == cart.Id && c.UserId == userId);

            if (!trackedCart.Items.Any())
            {
                throw new InvalidOperationException("Cart is empty.");
            }

            var reservation = new Reservation
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                TotalPrice = trackedCart.Items.Sum(item => item.UnitPrice * item.Quantity)
            };

            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();

            foreach (var cartItem in trackedCart.Items)
            {
                var remainingQuantity = cartItem.Quantity;
                var inventoryRows = await _context.Inventories
                    .Include(inventory => inventory.Branch)
                    .Where(inventory => inventory.ProductId == cartItem.ProductId && inventory.Quantity > 0)
                    .OrderBy(inventory => inventory.BranchId)
                    .ToListAsync();

                var availableQuantity = inventoryRows.Sum(inventory => inventory.Quantity);

                if (availableQuantity < cartItem.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Not enough stock for product '{cartItem.Product?.Name ?? cartItem.ProductId.ToString()}'. Available: {availableQuantity}.");
                }

                foreach (var inventory in inventoryRows)
                {
                    if (remainingQuantity == 0)
                    {
                        break;
                    }

                    var reservedQuantity = Math.Min(inventory.Quantity, remainingQuantity);
                    inventory.Quantity -= reservedQuantity;
                    remainingQuantity -= reservedQuantity;

                    await _context.ReservationItems.AddAsync(new ReservationItem
                    {
                        ReservationId = reservation.Id,
                        ProductId = cartItem.ProductId,
                        BranchId = inventory.BranchId,
                        Quantity = reservedQuantity,
                        UnitPrice = cartItem.UnitPrice
                    });
                }
            }

            _context.CartItems.RemoveRange(trackedCart.Items);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return await _context.Reservations
                .AsNoTracking()
                .Include(item => item.Items)
                    .ThenInclude(item => item.Product)
                .Include(item => item.Items)
                    .ThenInclude(item => item.Branch)
                .FirstAsync(item => item.Id == reservation.Id);
        }
    }
}
