using System;
using System.Collections.Generic;

namespace WebApplication1.ModelsDB;

public partial class EthnicCompositionExpandedDatum
{
    public string? Страна { get; set; }

    public string Национальность { get; set; } = null!;

    public short Год { get; set; }

    public double? ЧисленностьНародностей { get; set; }
}
