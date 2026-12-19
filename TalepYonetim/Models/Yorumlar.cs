using System;
using System.Collections.Generic;

namespace TalepYonetim.Models;

public partial class Yorumlar
{
    public int YorumId { get; set; }

    public int TalepId { get; set; }

    public int KullaniciId { get; set; }

    public string Metin { get; set; } = null!;

    public DateTime OlusturmaTarihi { get; set; }

    public virtual Kullanicilar Kullanici { get; set; } = null!;

    public virtual Talepler Talep { get; set; } = null!;
}
