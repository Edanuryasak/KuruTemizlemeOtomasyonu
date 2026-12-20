using KuruTemizleme.Business.Fiyatlandirma;
using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.Business.Modeller;
using KuruTemizleme.Business.Yardimcilar;
using KuruTemizleme.DataAccess.Repositories;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Servisler
{
    public class SiparisServisi
    {
        private readonly SiparisRepository _repo = new();
        private readonly FiyatRepository _fiyatRepo = new();
        private readonly IRepository<Musteri> _musteriRepo = new EfRepository<Musteri>();

        // ------------------------------------------------------------------ Listeleme

        public List<SiparisSatiri> Listele(bool sadeceAktif = false)
        {
            var liste = _repo.HepsiniGetir();
            if (sadeceAktif)
                liste = liste.Where(s => s.Durum.AktifMi()).ToList();
            return liste.Select(Satira).ToList();
        }

        public SiparisSatiri Getir(int id) =>
            Satira(_repo.IdIleGetir(id) ?? throw new IsKuraliException("Sipariş bulunamadı."));

        public List<DetaySatiri> Detaylar(int siparisId)
        {
            var siparis = _repo.IdIleGetir(siparisId);
            if (siparis == null)
                return new List<DetaySatiri>();

            return siparis.Detaylar.Select(d => new DetaySatiri
            {
                Kiyafet = d.KiyafetTuru?.Ad ?? "-",
                Hizmet = d.HizmetTuru?.Ad ?? "-",
                Adet = d.Adet,
                BirimFiyat = d.BirimFiyat,
                AraToplam = d.AraToplam,
                LekeNotu = d.LekeNotu ?? ""
            }).ToList();
        }

        private static SiparisSatiri Satira(Siparis s) => new()
        {
            Id = s.Id,
            DurumKodu = s.Durum,
            SiparisNo = s.SiparisNo,
            Musteri = s.Musteri?.AdSoyad ?? "-",
            Telefon = s.Musteri?.Telefon ?? "",
            AlisTarihi = s.AlisTarihi,
            TahminiTeslim = s.TahminiTeslimTarihi,
            Durum = s.Durum.Aciklama(),
            Ekspres = s.Ekspres,
            ParcaSayisi = s.Detaylar.Sum(d => d.Adet),
            Toplam = s.ToplamTutar,
            Odenen = s.OdenenTutar,
            Kalan = s.KalanTutar,
            Gecikmis = s.GecikmisMi,
            Personel = s.Personel?.AdSoyad ?? "-"
        };

        // ------------------------------------------------------------------ Yeni sipariş

        /// <summary>Kaydetmeden önce ekranda gösterilecek toplamı hesaplar.</summary>
        public decimal OnizlemeToplam(IEnumerable<SiparisKalemi> kalemler, bool ekspres) =>
            FiyatHesaplayiciFabrikasi.Olustur(ekspres).Hesapla(kalemler.Sum(k => k.Adet * k.BirimFiyat));

        public Siparis Olustur(int musteriId, int? personelId, bool ekspres, string? notlar,
                               IReadOnlyCollection<SiparisKalemi> kalemler)
        {
            if (musteriId <= 0 || _musteriRepo.IdIleGetir(musteriId) == null)
                throw new IsKuraliException("Lütfen geçerli bir müşteri seçin.");
            if (kalemler.Count == 0)
                throw new IsKuraliException("Siparişe en az bir kalem ekleyin.");

            var tarife = _fiyatRepo.HepsiniGetir();
            var hesaplayici = FiyatHesaplayiciFabrikasi.Olustur(ekspres);

            var siparis = new Siparis
            {
                SiparisNo = _repo.YeniSiparisNo(),
                MusteriId = musteriId,
                PersonelId = personelId,
                Ekspres = ekspres,
                Notlar = string.IsNullOrWhiteSpace(notlar) ? null : notlar.Trim(),
                AlisTarihi = DateTime.Now,
                Durum = SiparisDurumu.TeslimAlindi
            };

            int enUzunSure = 1;
            foreach (var k in kalemler)
            {
                // Fiyat arayüzden gelene değil, güncel tarifeye göre belirlenir
                var f = tarife.FirstOrDefault(x => x.KiyafetTuruId == k.KiyafetTuruId && x.HizmetTuruId == k.HizmetTuruId)
                    ?? throw new IsKuraliException("Seçilen kıyafet/hizmet için tarife bulunamadı.");

                try
                {
                    siparis.Detaylar.Add(new SiparisDetay
                    {
                        KiyafetTuruId = k.KiyafetTuruId,
                        HizmetTuruId = k.HizmetTuruId,
                        Adet = k.Adet,
                        BirimFiyat = f.Fiyat,
                        LekeNotu = string.IsNullOrWhiteSpace(k.LekeNotu) ? null : k.LekeNotu.Trim()
                    });
                }
                catch (ArgumentException ex)
                {
                    throw new IsKuraliException(ex.Message, ex);
                }

                enUzunSure = Math.Max(enUzunSure, f.HizmetTuru.IslemSuresiGun);
            }

            siparis.ToplamTutar = hesaplayici.Hesapla(siparis.Detaylar.Sum(d => d.AraToplam));
            siparis.TahminiTeslimTarihi = DateTime.Today.AddDays(hesaplayici.TeslimSuresi(enUzunSure));

            _repo.Ekle(siparis);
            return siparis;
        }

        // ------------------------------------------------------------------ Durum & ödeme

        /// <summary>Siparişi bir sonraki aşamaya geçirir ve yeni durumu döndürür.</summary>
        public SiparisDurumu DurumIlerlet(int id)
        {
            SiparisDurumu yeni = default;
            _repo.Degistir(id, s =>
            {
                var sonraki = s.Durum.Sonraki()
                    ?? throw new IsKuraliException($"'{s.Durum.Aciklama()}' durumundaki sipariş ilerletilemez.");

                if (sonraki == SiparisDurumu.TeslimEdildi && s.KalanTutar > 0)
                    throw new IsKuraliException(
                        $"Siparişin {s.KalanTutar:n2} TL ödenmemiş tutarı var.\nTeslim etmeden önce ödeme alın.");

                s.Durum = sonraki;
                if (sonraki == SiparisDurumu.TeslimEdildi)
                    s.TeslimEdilmeTarihi = DateTime.Now;
                yeni = sonraki;
            });
            return yeni;
        }

        public void IptalEt(int id)
        {
            _repo.Degistir(id, s =>
            {
                if (!s.Durum.AktifMi())
                    throw new IsKuraliException($"'{s.Durum.Aciklama()}' durumundaki sipariş iptal edilemez.");
                if (s.OdenenTutar > 0)
                    throw new IsKuraliException("Ödemesi alınmış sipariş iptal edilemez. Önce iade işlemi yapılmalı.");
                s.Durum = SiparisDurumu.IptalEdildi;
            });
        }

        public void OdemeAl(int id, decimal tutar, OdemeTipi tip)
        {
            _repo.Degistir(id, s =>
            {
                if (s.Durum == SiparisDurumu.IptalEdildi)
                    throw new IsKuraliException("İptal edilmiş siparişe ödeme alınamaz.");
                if (s.KalanTutar <= 0)
                    throw new IsKuraliException("Bu siparişin ödenecek tutarı kalmadı.");
                if (tutar > s.KalanTutar)
                    throw new IsKuraliException($"Ödeme, kalan tutardan ({s.KalanTutar:n2} TL) fazla olamaz.");

                try
                {
                    s.Odemeler.Add(new Odeme { Tutar = tutar, OdemeTipi = tip, OdemeTarihi = DateTime.Now });
                }
                catch (ArgumentException ex)
                {
                    throw new IsKuraliException(ex.Message, ex);
                }
            });
        }

        // ------------------------------------------------------------------ Gösterge paneli

        public PanoOzeti PanoOzeti()
        {
            var siparisler = _repo.HepsiniGetir();
            var bugun = DateTime.Today;
            var aktifler = siparisler.Where(s => s.Durum.AktifMi()).ToList();

            return new PanoOzeti
            {
                ToplamMusteri = _musteriRepo.HepsiniGetir().Count,
                AktifSiparis = aktifler.Count,
                HazirBekleyen = aktifler.Count(s => s.Durum == SiparisDurumu.Hazir),
                Geciken = aktifler.Count(s => s.GecikmisMi),
                BugunAlinan = siparisler.Count(s => s.AlisTarihi.Date == bugun),
                BugunTahsilat = siparisler.SelectMany(s => s.Odemeler)
                                          .Where(o => o.OdemeTarihi.Date == bugun)
                                          .Sum(o => o.Tutar),
                ToplamAlacak = aktifler.Sum(s => s.KalanTutar)
            };
        }

        /// <summary>Gösterge panelinde listelenecek, ilgilenilmesi gereken siparişler.</summary>
        public List<SiparisSatiri> DikkatGerektirenler() =>
            Listele(sadeceAktif: true)
                .Where(s => s.Gecikmis || s.DurumKodu == SiparisDurumu.Hazir)
                .OrderByDescending(s => s.Gecikmis)
                .ThenBy(s => s.TahminiTeslim)
                .ToList();
    }
}
