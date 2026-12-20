using KuruTemizleme.Entities;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizleme.DataAccess
{
    /// <summary>
    /// Entity Framework Core veritabanı bağlamı. Her DbSet bir tabloya karşılık gelir.
    /// </summary>
    public class KuruTemizlemeContext : DbContext
    {
        static KuruTemizlemeContext()
        {
            // DateTime değerlerini PostgreSQL'e saat dilimi dönüşümü yapmadan yazar.
            // (WinForms'tan gelen yerel saatlerle "UTC olmalı" hatası alınmasını önler.)
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        public KuruTemizlemeContext() { }

        public KuruTemizlemeContext(DbContextOptions<KuruTemizlemeContext> options) : base(options) { }

        public DbSet<Musteri> Musteriler => Set<Musteri>();
        public DbSet<Personel> Personeller => Set<Personel>();
        public DbSet<KiyafetTuru> KiyafetTurleri => Set<KiyafetTuru>();
        public DbSet<HizmetTuru> HizmetTurleri => Set<HizmetTuru>();
        public DbSet<FiyatTarifesi> FiyatTarifeleri => Set<FiyatTarifesi>();
        public DbSet<Siparis> Siparisler => Set<Siparis>();
        public DbSet<SiparisDetay> SiparisDetaylari => Set<SiparisDetay>();
        public DbSet<Odeme> Odemeler => Set<Odeme>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseNpgsql(BaglantiAyarlari.BaglantiCumlesi());

            // Veritabanı ilk oluşturulduğunda (dotnet ef database update / Migrate) başlangıç verilerini ekler.
            optionsBuilder.UseSeeding((context, _) =>
                VarsayilanVeriler.Yukle((KuruTemizlemeContext)context));
            optionsBuilder.UseAsyncSeeding((context, _, _) =>
            {
                VarsayilanVeriler.Yukle((KuruTemizlemeContext)context);
                return Task.CompletedTask;
            });
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Tüm para alanları: toplam 10 hane, virgülden sonra 2 hane
            configurationBuilder.Properties<decimal>().HavePrecision(10, 2);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---------- Müşteri ----------
            modelBuilder.Entity<Musteri>(e =>
            {
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Soyad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Telefon).HasMaxLength(11).IsRequired();
                e.Property(x => x.Adres).HasMaxLength(250);
                e.Property(x => x.Eposta).HasMaxLength(100);
                e.HasIndex(x => x.Telefon).IsUnique();
            });

            // ---------- Personel ----------
            modelBuilder.Entity<Personel>(e =>
            {
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Soyad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Telefon).HasMaxLength(11).IsRequired();
                e.Property(x => x.KullaniciAdi).HasMaxLength(30).IsRequired();
                e.Property(x => x.SifreHash).HasMaxLength(64).IsRequired();
                e.Property(x => x.Rol).HasConversion<string>().HasMaxLength(20);
                e.HasIndex(x => x.KullaniciAdi).IsUnique();
            });

            // ---------- Kıyafet & Hizmet türleri ----------
            modelBuilder.Entity<KiyafetTuru>(e =>
            {
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.Property(x => x.Aciklama).HasMaxLength(200);
                e.HasIndex(x => x.Ad).IsUnique();
            });

            modelBuilder.Entity<HizmetTuru>(e =>
            {
                e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
                e.HasIndex(x => x.Ad).IsUnique();
            });

            // ---------- Fiyat tarifesi (Kıyafet x Hizmet) ----------
            modelBuilder.Entity<FiyatTarifesi>(e =>
            {
                e.HasIndex(x => new { x.KiyafetTuruId, x.HizmetTuruId }).IsUnique();
                e.HasOne(x => x.KiyafetTuru).WithMany(k => k.Fiyatlar)
                    .HasForeignKey(x => x.KiyafetTuruId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.HizmetTuru).WithMany(h => h.Fiyatlar)
                    .HasForeignKey(x => x.HizmetTuruId).OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- Sipariş ----------
            modelBuilder.Entity<Siparis>(e =>
            {
                e.Property(x => x.SiparisNo).HasMaxLength(30).IsRequired();
                e.HasIndex(x => x.SiparisNo).IsUnique();
                e.Property(x => x.Durum).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.Notlar).HasMaxLength(500);

                // Siparişi olan müşteri silinemez (iş katmanında anlamlı mesaj verilecek)
                e.HasOne(x => x.Musteri).WithMany(m => m.Siparisler)
                    .HasForeignKey(x => x.MusteriId).OnDelete(DeleteBehavior.Restrict);

                // Personel silinirse sipariş kalır, PersonelId boşalır
                e.HasOne(x => x.Personel).WithMany(p => p.Siparisler)
                    .HasForeignKey(x => x.PersonelId).OnDelete(DeleteBehavior.SetNull);
            });

            // ---------- Sipariş detayı ----------
            modelBuilder.Entity<SiparisDetay>(e =>
            {
                e.Property(x => x.LekeNotu).HasMaxLength(500);

                // Sipariş silinirse satırları da silinir
                e.HasOne(x => x.Siparis).WithMany(s => s.Detaylar)
                    .HasForeignKey(x => x.SiparisId).OnDelete(DeleteBehavior.Cascade);

                // Siparişte kullanılmış kıyafet/hizmet türü silinemez
                e.HasOne(x => x.KiyafetTuru).WithMany()
                    .HasForeignKey(x => x.KiyafetTuruId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.HizmetTuru).WithMany()
                    .HasForeignKey(x => x.HizmetTuruId).OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- Ödeme ----------
            modelBuilder.Entity<Odeme>(e =>
            {
                e.Property(x => x.OdemeTipi).HasConversion<string>().HasMaxLength(20);
                e.HasOne(x => x.Siparis).WithMany(s => s.Odemeler)
                    .HasForeignKey(x => x.SiparisId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
