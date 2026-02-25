using System;
using System.Collections.Generic;

namespace WebApplication1.ModelsDB;

public partial class InformationAboutRussianGermansInArab
{
    public int Код { get; set; }

    public string Название { get; set; } = null!;

    public string? Раса { get; set; }

    public string? Язык { get; set; }
}
