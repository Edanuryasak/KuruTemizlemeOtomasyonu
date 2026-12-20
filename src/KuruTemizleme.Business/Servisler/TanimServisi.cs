using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.Business.Modeller;
using KuruTemizleme.DataAccess.Repositories;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Servisler
{
    /// <summary>Kıyafet türleri, hizmet türleri ve fiyat tarifesi işlemleri.</summary>
    public class TanimServisi
    {
        private readonly IRepository<KiyafetTuru> _kiyafetRepo = new EfRepository<KiyafetTuru>();
        private readonly IRepository<HizmetTuru> _hizmetRepo = new EfRepository<HizmetTuru>();
        private readonly FiyatRepository _fiyatRepo = new();

        // Sık kullanılan tarife bellekte tutulur (Dictionary + generic koleksiyon kullanımı)
        private Dictionary<(int KiyafetId, int HizmetId), decimal>? _fiyatOnbellegi;

        public List<KiyafetTuru> KiyafetTurleri() => _kiyafetRepo.HepsiniGetir().OrderBy(k => k.Ad).ToList();

        public List<HizmetTuru> HizmetTurleri() => _hizmetRepo.HepsiniGetir().OrderBy(h => h.Ad).ToList();

        public List<FiyatSatiri> Fiyatlar() =>
            _fiyatRepo.HepsiniGetir()
                .Select(f => new FiyatSatiri
                {
                    Id = f.Id,
                    Kiyafet = f.KiyafetTuru.Ad,
                    Hizmet = f.HizmetTuru.Ad,
                    Sure = f.HizmetTuru.IslemSuresiGun,
                    Fiyat = f.Fiyat
                })
                .ToList();

        public decimal FiyatGetir(int kiyafetTuruId, int hizmetTuruId)
        {
            _fiyatOnbellegi ??= _fiyatRepo.HepsiniGetir()
                .ToDictionary(f => (f.KiyafetTuruId, f.HizmetTuruId), f => f.Fiyat);

            if (_fiyatOnbellegi.TryGetValue((kiyafetTuruId, hizmetTuruId), out var fiyat))
                return fiyat;

            throw new IsKuraliException("Bu kıyafet ve hizmet için fiyat tarifesi tanımlı değil.");
        }

        public void FiyatGuncelle(int fiyatId, decimal yeniFiyat)
        {
            var tarife = _fiyatRepo.IdIleGetir(fiyatId)
                ?? throw new IsKuraliException("Fiyat kaydı bulunamadı.");
            try
            {
                tarife.Fiyat = yeniFiyat; // Entity içindeki doğrulama: fiyat > 0 olmalı
            }
            catch (ArgumentException ex)
            {
                throw new IsKuraliException(ex.Message, ex);
            }
            _fiyatRepo.Guncelle(tarife);
            _fiyatOnbellegi = null;
        }
    }
}
