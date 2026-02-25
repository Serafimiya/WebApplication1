using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using WebApplication1.ModelsDB;

namespace WebApplication1.ModelsDB;

public partial class Countries
{
    public int Idcountries { get; set; }

    public string Name { get; set; } = null!;

    public string? Continent { get; set; }

    public string? Capital { get; set; }

    public double? Population { get; set; }

    public virtual ICollection<CountryEthnicComposition> CountryEthnicCompositions { get; set; } = new List<CountryEthnicComposition>();
}
