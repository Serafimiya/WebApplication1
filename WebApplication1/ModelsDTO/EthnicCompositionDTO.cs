namespace WebApplication1.ModelsDTO
{
    public class EthnicCompositionDTO
    {
        public string? Country { get; set; }
        public string Nationality { get; set; } = null!;
        public short Year { get; set; }
        public double? PopulationCount { get; set; }
    }
}
