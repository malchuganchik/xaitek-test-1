using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Interfaces;

namespace ElectronicsStore.Application.Services
{
    public class CartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IProductRepository _productRepository;
        private readonly IReservationRepository _reservationRepository;

        public CartService(
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository,
            IProductRepository productRepository,
            IReservationRepository reservationRepository)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
            _reservationRepository = reservationRepository;
        }

        public async Task<CartDto> GetCartAsync(int userId)
        {
            var cart = await _cartRepository.GetUserCartAsync(userId);
            return MapToDto(cart);
        }

        public async Task<CartDto> AddToCartAsync(int userId, AddToCartDto dto)
        {
            if (dto.Quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dto.Quantity), "Quantity must be greater than zero.");
            }

            var product = await _productRepository.GetProductByIdAsync(dto.ProductId);

            if (product == null)
            {
                throw new InvalidOperationException("Product not found.");
            }

            await _cartItemRepository.AddItemAsync(userId, product.Id, dto.Quantity, product.Price);
            return await GetCartAsync(userId);
        }

        public async Task<CartDto> UpdateQuantityAsync(int userId, int itemId, UpdateCartItemDto dto)
        {
            if (dto.Quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dto.Quantity), "Quantity must be greater than zero.");
            }

            var item = await _cartItemRepository.UpdateQuantityAsync(userId, itemId, dto.Quantity);

            if (item == null)
            {
                throw new InvalidOperationException("Cart item not found.");
            }

            return await GetCartAsync(userId);
        }

        public async Task<CartDto> RemoveFromCartAsync(int userId, int itemId)
        {
            var removed = await _cartItemRepository.RemoveItemAsync(userId, itemId);

            if (!removed)
            {
                throw new InvalidOperationException("Cart item not found.");
            }

            return await GetCartAsync(userId);
        }

        public async Task ClearCartAsync(int userId)
        {
            await _cartRepository.ClearCartAsync(userId);
        }

        public async Task<ReservationDto> ConfirmCartAsync(int userId)
        {
            var cart = await _cartRepository.GetUserCartAsync(userId);

            if (!cart.Items.Any())
            {
                throw new InvalidOperationException("Cart is empty.");
            }

            var reservation = await _reservationRepository.CreateFromCartAsync(userId, cart);
            return MapReservationToDto(reservation);
        }

        private static CartDto MapToDto(Cart cart)
        {
            var items = cart.Items
                .OrderBy(item => item.Id)
                .Select(MapItemToDto)
                .ToList();

            return new CartDto
            {
                Items = items,
                TotalPrice = items.Sum(item => item.TotalPrice)
            };
        }

        private static CartItemDto MapItemToDto(CartItem item)
        {
            return new CartItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? string.Empty,
                ProductImage = string.Empty,
                Price = item.UnitPrice,
                Quantity = item.Quantity,
                TotalPrice = item.UnitPrice * item.Quantity
            };
        }

        private static ReservationDto MapReservationToDto(Reservation reservation)
        {
            var items = reservation.Items
                .OrderBy(item => item.Id)
                .Select(item => new ReservationItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product?.Name ?? string.Empty,
                    BranchId = item.BranchId,
                    BranchName = item.Branch?.Name ?? string.Empty,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.UnitPrice * item.Quantity
                })
                .ToList();

            return new ReservationDto
            {
                Id = reservation.Id,
                CreatedAt = reservation.CreatedAt,
                TotalPrice = reservation.TotalPrice,
                Items = items
            };
        }
    }
}
