using System.Collections.Generic;

namespace ElectronicsStore.Domain.Entities
{
    public class Catalog
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Category> Categories { get; set; } = new List<Category>();
    }
}
