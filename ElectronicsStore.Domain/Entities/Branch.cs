namespace ElectronicsStore.Domain.Entities
{
    public class Branch
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
        public ICollection<ReservationItem> ReservationItems { get; set; } = new List<ReservationItem>();
    }
}
