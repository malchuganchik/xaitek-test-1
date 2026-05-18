namespace ElectronicsStore.Application.DTOs
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<ReservationItemDto> Items { get; set; } = new List<ReservationItemDto>();
    }
}
