namespace ElectronicsStore.Domain.Entities
{
    public class PriceList
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
