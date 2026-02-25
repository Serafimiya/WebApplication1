namespace WebApplication1.ModelsDTO
{
    public class CountryCreateDTO
    {
        public string Name { get; set; } = null!;
        public string? Capital { get; set; }
        public double? Population { get; set; }
        public string? Continent { get; set; }
    }
}
