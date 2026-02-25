namespace WebApplication1.ModelsDTO
{
    public class EthnicCompositionCreateDTO
    {
        public int CountryId { get; set; }
        public int NationalityId { get; set; }
        public short Year { get; set; }
        public double? PopulationCount { get; set; }
    }
}
