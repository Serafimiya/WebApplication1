using System;
using System.Collections.Generic;

namespace WebApplication1.ModelsDB;

public partial class Nationality
{
    public int Idnationalities { get; set; }

    public string Name { get; set; } = null!;

    public string? Race { get; set; }

    public string? Language { get; set; }

    public virtual ICollection<CountryEthnicComposition> CountryEthnicCompositions { get; set; } = new List<CountryEthnicComposition>();
}
