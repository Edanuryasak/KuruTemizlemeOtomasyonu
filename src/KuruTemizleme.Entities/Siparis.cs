using KuruTemizleme.Entities.Ortak;

namespace KuruTemizleme.Entities
{
    public class Siparis : BaseEntity
    {
        /// <summary>Müşteriye verilen fiş numarası, örn. KT-20261220-0001</summary>
        public string SiparisNo { get; set; } = string.Empty;

        public int MusteriId { get; set; }
        public Musteri Musteri { get; set; } = null!;

        /// <summary>Siparişi teslim alan personel (personel silinirse boş kalır).</summary>
        public int? PersonelId { get; set; }
        public Personel? Personel { get; set; }

        public DateTime AlisTarihi { get; set; } = DateTime.Now;

        public DateTime TahminiTeslimTarihi { get; set; }

        public DateTime? TeslimEdilmeTarihi { get; set; }

        public SiparisDurumu Durum { get; set; } = SiparisDurumu.TeslimAlindi;

        /// <summary>Ekspres siparişlerde fiyat farkı uygulanır.</summary>
        public bool Ekspres { get; set; }

        public string? Notlar { get; set; }

        public decimal ToplamTutar { get; set; }

        public ICollection<SiparisDetay> Detaylar { get; set; } = new List<SiparisDetay>();

        public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();

        // ---- Hesaplanan (veritabanına yazılmayan) özellikler ----
        public decimal OdenenTutar => Odemeler.Sum(o => o.Tutar);

        public decimal KalanTutar => ToplamTutar - OdenenTutar;

        public bool GecikmisMi =>
            Durum != SiparisDurumu.TeslimEdildi &&
            Durum != SiparisDurumu.IptalEdildi &&
            DateTime.Now.Date > TahminiTeslimTarihi.Date;
    }
}
