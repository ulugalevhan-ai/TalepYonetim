using System;
using System.Collections.Generic;

namespace TalepYonetim.Models;

public partial class Kategoriler
{
    public int KategoriId { get; set; }

    public string KategoriAdi { get; set; } = null!;

    public virtual ICollection<Talepler> Talepler { get; set; } = new List<Talepler>();
}
