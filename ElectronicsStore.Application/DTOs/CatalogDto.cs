namespace ElectronicsStore.Application.DTOs
{
    public class CatalogDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
    }
}
