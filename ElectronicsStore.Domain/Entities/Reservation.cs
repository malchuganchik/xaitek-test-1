namespace ElectronicsStore.Domain.Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public decimal TotalPrice { get; set; }

        public User? User { get; set; }
        public ICollection<ReservationItem> Items { get; set; } = new List<ReservationItem>();
    }
}
