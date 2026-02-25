using System;
using System.Collections.Generic;

namespace WebApplication1.ModelsDB;

public partial class CountryEthnicComposition
{
    public int IdcountryEthnicComposition { get; set; }

    public int Idcountries { get; set; }

    public int Idnationalities { get; set; }

    public int Year { get; set; }

    public int Population { get; set; }

    public virtual Countries IdcountriesNavigation { get; set; } = null!;

    public virtual Nationality IdnationalitiesNavigation { get; set; } = null!;
}
