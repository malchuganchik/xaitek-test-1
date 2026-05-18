namespace ElectronicsStore.Domain.Entities
{
    public class ReservationItem
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int ProductId { get; set; }
        public int BranchId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public Reservation? Reservation { get; set; }
        public Product? Product { get; set; }
        public Branch? Branch { get; set; }
    }
}
