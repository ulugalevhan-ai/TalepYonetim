using System;
using System.Collections.Generic;

namespace TalepYonetim.Models;

public partial class Kullanicilar
{
    public int KullaniciId { get; set; }

    public string AdSoyad { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SifreHash { get; set; } = null!;

    public int RolId { get; set; }

    public bool AktifMi { get; set; }

    public DateTime KayitTarihi { get; set; }

    public virtual Roller Rol { get; set; } = null!;

    public virtual ICollection<TalepGecmisi> TalepGecmisi { get; set; } = new List<TalepGecmisi>();

    public virtual ICollection<Talepler> TaleplerAtananUzman { get; set; } = new List<Talepler>();

    public virtual ICollection<Talepler> TaleplerOlusturan { get; set; } = new List<Talepler>();

    public virtual ICollection<Yorumlar> Yorumlar { get; set; } = new List<Yorumlar>();
}
