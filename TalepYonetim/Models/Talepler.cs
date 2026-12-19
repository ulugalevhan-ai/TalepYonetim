using System;
using System.Collections.Generic;

namespace TalepYonetim.Models;

public partial class Talepler
{
    public int TalepId { get; set; }

    public string Baslik { get; set; } = null!;

    public string Aciklama { get; set; } = null!;

    public int KategoriId { get; set; }

    public string Oncelik { get; set; } = null!;

    public string Durum { get; set; } = null!;

    public int OlusturanId { get; set; }

    public int? AtananUzmanId { get; set; }

    public DateTime OlusturmaTarihi { get; set; }

    public DateTime? GuncellemeTarihi { get; set; }

    public virtual Kullanicilar? AtananUzman { get; set; }

    public virtual Kategoriler Kategori { get; set; } = null!;

    public virtual Kullanicilar Olusturan { get; set; } = null!;

    public virtual ICollection<TalepGecmisi> TalepGecmisi { get; set; } = new List<TalepGecmisi>();

    public virtual ICollection<Yorumlar> Yorumlar { get; set; } = new List<Yorumlar>();
}
