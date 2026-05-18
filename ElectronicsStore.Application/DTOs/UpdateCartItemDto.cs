using System.ComponentModel.DataAnnotations;

namespace ElectronicsStore.Application.DTOs
{
    public class UpdateCartItemDto
    {
        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
