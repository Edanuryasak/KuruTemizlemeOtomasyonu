using System.ComponentModel;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Modeller
{
    /// <summary>Sipariş listesinde (grid) gösterilen satır. [DisplayName] sütun başlığını belirler.</summary>
    public class SiparisSatiri
    {
        [Browsable(false)] public int Id { get; init; }
        [Browsable(false)] public SiparisDurumu DurumKodu { get; init; }

        [DisplayName("Fiş No")] public string SiparisNo { get; init; } = "";
        [DisplayName("Müşteri")] public string Musteri { get; init; } = "";
        [DisplayName("Telefon")] public string Telefon { get; init; } = "";
        [DisplayName("Alış Tarihi")] public DateTime AlisTarihi { get; init; }
        [DisplayName("Tahmini Teslim")] public DateTime TahminiTeslim { get; init; }
        [DisplayName("Durum")] public string Durum { get; init; } = "";
        [DisplayName("Ekspres")] public bool Ekspres { get; init; }
        [DisplayName("Parça")] public int ParcaSayisi { get; init; }
        [DisplayName("Toplam")] public decimal Toplam { get; init; }
        [DisplayName("Ödenen")] public decimal Odenen { get; init; }
        [DisplayName("Kalan")] public decimal Kalan { get; init; }
        [DisplayName("Gecikmiş")] public bool Gecikmis { get; init; }
        [DisplayName("Teslim Alan")] public string Personel { get; init; } = "";
    }

    /// <summary>Siparişin kalem (detay) satırı.</summary>
    public class DetaySatiri
    {
        [DisplayName("Kıyafet")] public string Kiyafet { get; init; } = "";
        [DisplayName("Hizmet")] public string Hizmet { get; init; } = "";
        [DisplayName("Adet")] public int Adet { get; init; }
        [DisplayName("Birim Fiyat")] public decimal BirimFiyat { get; init; }
        [DisplayName("Ara Toplam")] public decimal AraToplam { get; init; }
        [DisplayName("Leke / Not")] public string LekeNotu { get; init; } = "";
    }

    /// <summary>Fiyat tarifesi ekranındaki satır (sadece Fiyat düzenlenebilir).</summary>
    public class FiyatSatiri
    {
        [Browsable(false)] public int Id { get; init; }
        [DisplayName("Kıyafet")] public string Kiyafet { get; init; } = "";
        [DisplayName("Hizmet")] public string Hizmet { get; init; } = "";
        [DisplayName("İşlem Süresi (gün)")] public int Sure { get; init; }
        [DisplayName("Fiyat")] public decimal Fiyat { get; set; }
    }

    /// <summary>Yeni sipariş oluştururken arayüzden iş katmanına gelen kalem bilgisi.</summary>
    public class SiparisKalemi
    {
        public int KiyafetTuruId { get; init; }
        public int HizmetTuruId { get; init; }
        public int Adet { get; init; }
        public decimal BirimFiyat { get; init; }
        public string? LekeNotu { get; init; }
    }

    /// <summary>Gösterge paneli özet sayıları.</summary>
    public class PanoOzeti
    {
        public int ToplamMusteri { get; init; }
        public int AktifSiparis { get; init; }
        public int HazirBekleyen { get; init; }
        public int Geciken { get; init; }
        public int BugunAlinan { get; init; }
        public decimal BugunTahsilat { get; init; }
        public decimal ToplamAlacak { get; init; }

        /// <summary>Yapay zeka asistanına bağlam olarak verilen düz metin özet.</summary>
        public string MetinOzeti() =>
            $"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}. Toplam müşteri: {ToplamMusteri}. " +
            $"Aktif sipariş: {AktifSiparis} (hazır bekleyen: {HazirBekleyen}, geciken: {Geciken}). " +
            $"Bugün alınan sipariş: {BugunAlinan}. Bugünkü tahsilat: {BugunTahsilat:n2} TL. " +
            $"Müşterilerden toplam alacak: {ToplamAlacak:n2} TL.";
    }
}
