using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TalepYonetim.Models;

public partial class TalepYonetimContext : DbContext
{
    public TalepYonetimContext(DbContextOptions<TalepYonetimContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Kategoriler> Kategoriler { get; set; }

    public virtual DbSet<Kullanicilar> Kullanicilar { get; set; }

    public virtual DbSet<Roller> Roller { get; set; }

    public virtual DbSet<TalepGecmisi> TalepGecmisi { get; set; }

    public virtual DbSet<Talepler> Talepler { get; set; }

    public virtual DbSet<Yorumlar> Yorumlar { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategoriler>(entity =>
        {
            entity.HasKey(e => e.KategoriId).HasName("PK__Kategori__1782CC72120111ED");

            entity.HasIndex(e => e.KategoriAdi, "UQ__Kategori__110FF79E24CF1A22").IsUnique();

            entity.Property(e => e.KategoriAdi).HasMaxLength(50);
        });

        modelBuilder.Entity<Kullanicilar>(entity =>
        {
            entity.HasKey(e => e.KullaniciId).HasName("PK__Kullanic__E011F77BD1DAF12D");

            entity.HasIndex(e => e.Email, "UQ__Kullanic__A9D1053471E66DA0").IsUnique();

            entity.Property(e => e.AdSoyad).HasMaxLength(100);
            entity.Property(e => e.AktifMi).HasDefaultValue(true);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.KayitTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SifreHash).HasMaxLength(256);

            entity.HasOne(d => d.Rol).WithMany(p => p.Kullanicilar)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Kullanicilar_Roller");
        });

        modelBuilder.Entity<Roller>(entity =>
        {
            entity.HasKey(e => e.RolId).HasName("PK__Roller__F92302F1E36769B8");

            entity.HasIndex(e => e.RolAdi, "UQ__Roller__85F2635DBEEDB69D").IsUnique();

            entity.Property(e => e.RolAdi).HasMaxLength(50);
        });

        modelBuilder.Entity<TalepGecmisi>(entity =>
        {
            entity.HasKey(e => e.GecmisId).HasName("PK__TalepGec__F885ABE3440CBC8E");

            entity.Property(e => e.EskiDurum).HasMaxLength(20);
            entity.Property(e => e.Tarih)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.YeniDurum).HasMaxLength(20);

            entity.HasOne(d => d.Degistiren).WithMany(p => p.TalepGecmisi)
                .HasForeignKey(d => d.DegistirenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TalepGecmisi_Kullanicilar");

            entity.HasOne(d => d.Talep).WithMany(p => p.TalepGecmisi)
                .HasForeignKey(d => d.TalepId)
                .HasConstraintName("FK_TalepGecmisi_Talepler");
        });

        modelBuilder.Entity<Talepler>(entity =>
        {
            entity.HasKey(e => e.TalepId).HasName("PK__Talepler__AF6511A321C9352A");

            entity.Property(e => e.Baslik).HasMaxLength(200);
            entity.Property(e => e.Durum)
                .HasMaxLength(20)
                .HasDefaultValue("Açık");
            entity.Property(e => e.GuncellemeTarihi).HasColumnType("datetime");
            entity.Property(e => e.OlusturmaTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Oncelik)
                .HasMaxLength(20)
                .HasDefaultValue("Orta");

            entity.HasOne(d => d.AtananUzman).WithMany(p => p.TaleplerAtananUzman)
                .HasForeignKey(d => d.AtananUzmanId)
                .HasConstraintName("FK_Talepler_AtananUzman");

            entity.HasOne(d => d.Kategori).WithMany(p => p.Talepler)
                .HasForeignKey(d => d.KategoriId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Talepler_Kategoriler");

            entity.HasOne(d => d.Olusturan).WithMany(p => p.TaleplerOlusturan)
                .HasForeignKey(d => d.OlusturanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Talepler_Olusturan");
        });

        modelBuilder.Entity<Yorumlar>(entity =>
        {
            entity.HasKey(e => e.YorumId).HasName("PK__Yorumlar__F2BE14E82F2CB170");

            entity.Property(e => e.Metin).HasMaxLength(1000);
            entity.Property(e => e.OlusturmaTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Yorumlar)
                .HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Yorumlar_Kullanicilar");

            entity.HasOne(d => d.Talep).WithMany(p => p.Yorumlar)
                .HasForeignKey(d => d.TalepId)
                .HasConstraintName("FK_Yorumlar_Talepler");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
