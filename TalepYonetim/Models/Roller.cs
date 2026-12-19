using System;
using System.Collections.Generic;

namespace TalepYonetim.Models;

public partial class Roller
{
    public int RolId { get; set; }

    public string RolAdi { get; set; } = null!;

    public virtual ICollection<Kullanicilar> Kullanicilar { get; set; } = new List<Kullanicilar>();
}
