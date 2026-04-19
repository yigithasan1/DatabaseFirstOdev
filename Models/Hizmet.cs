using System;
using System.Collections.Generic;

namespace DatabaseFirstOdev.Models;

public partial class Hizmet
{
    public int HizmetId { get; set; }

    public string HizmetAdi { get; set; } = null!;

    public decimal? Ucret { get; set; }

    public int? SektorId { get; set; }

    public virtual Sektor? Sektor { get; set; }
}
