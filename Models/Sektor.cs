using System;
using System.Collections.Generic;

namespace DatabaseFirstOdev.Models;

public partial class Sektor
{
    public int SektorId { get; set; }

    public string SektorAdi { get; set; } = null!;

    public string? SektorAciklama { get; set; }

    public virtual ICollection<Hizmet> Hizmets { get; set; } = new List<Hizmet>();
}
