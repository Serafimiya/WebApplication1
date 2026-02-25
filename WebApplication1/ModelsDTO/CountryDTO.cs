using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountriesMobileApp.DTO
{
    public class CountryDTO
    {
        public int Idcountries { get; set; }
        public string Name { get; set; } = null!;
        public string? Capital { get; set; }
        public double? Population { get; set; }
        public string? Continent { get; set; }
    }
}
