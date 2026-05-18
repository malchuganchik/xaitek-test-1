namespace ElectronicsStore.Application.DTOs
{
    public class CartDto
    {
        public IEnumerable<CartItemDto> Items { get; set; } = new List<CartItemDto>();
        public decimal TotalPrice { get; set; }
    }
}
