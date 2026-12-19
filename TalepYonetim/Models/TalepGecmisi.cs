using System;
using System.Collections.Generic;

namespace TalepYonetim.Models;

public partial class TalepGecmisi
{
    public int GecmisId { get; set; }

    public int TalepId { get; set; }

    public string? EskiDurum { get; set; }

    public string YeniDurum { get; set; } = null!;

    public int DegistirenId { get; set; }

    public DateTime Tarih { get; set; }

    public virtual Kullanicilar Degistiren { get; set; } = null!;

    public virtual Talepler Talep { get; set; } = null!;
}
