using System;
using System.Collections.Generic;

namespace WebApplication1.ModelsDB;

public partial class TheFirstTwoCountry
{
    public int Номер { get; set; }

    public string? Название { get; set; }

    public string? Материк { get; set; }

    public string? Столица { get; set; }

    public double? ЧисленностьНаселенияМлн { get; set; }
}
