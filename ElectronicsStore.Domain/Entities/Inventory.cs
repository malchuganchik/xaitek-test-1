namespace ElectronicsStore.Domain.Entities
{
    public class Inventory
    {
        public int BranchId { get; set; }
        public Branch? Branch { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int Quantity { get; set; }
    }
}
