using KuruTemizleme.Entities;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizleme.DataAccess.Repositories
{
    /// <summary>
    /// Sipariş tablosuna özel repository. Genel EfRepository'den kalıtım alır ve
    /// listeleme metotlarını ilişkili tabloları (müşteri, detaylar, ödemeler) da getirecek şekilde ezer (override).
    /// </summary>
    public class SiparisRepository : EfRepository<Siparis>
    {
        private static IQueryable<Siparis> Detayli(KuruTemizlemeContext db) =>
            db.Siparisler
                .AsNoTracking()
                .Include(s => s.Musteri)
                .Include(s => s.Personel)
                .Include(s => s.Detaylar).ThenInclude(d => d.KiyafetTuru)
                .Include(s => s.Detaylar).ThenInclude(d => d.HizmetTuru)
                .Include(s => s.Odemeler)
                .AsSplitQuery();

        public override List<Siparis> HepsiniGetir()
        {
            using var db = YeniContext();
            return Detayli(db).OrderByDescending(s => s.AlisTarihi).ToList();
        }

        public override Siparis? IdIleGetir(int id)
        {
            using var db = YeniContext();
            return Detayli(db).FirstOrDefault(s => s.Id == id);
        }

        /// <summary>KT-YYYYAAGG-0001 biçiminde, gün içinde sıralı yeni fiş numarası üretir.</summary>
        public string YeniSiparisNo()
        {
            using var db = YeniContext();
            var onEk = $"KT-{DateTime.Now:yyyyMMdd}-";
            var bugunku = db.Siparisler.Count(s => s.SiparisNo.StartsWith(onEk));
            return $"{onEk}{bugunku + 1:0000}";
        }

        /// <summary>
        /// Siparişi (ödemeleriyle birlikte) takip edilen şekilde yükler, verilen işlemi uygular ve kaydeder.
        /// Durum değiştirme, ödeme alma gibi güncellemeler bu metotla yapılır.
        /// </summary>
        public void Degistir(int id, Action<Siparis> islem)
        {
            using var db = YeniContext();
            var siparis = db.Siparisler
                .Include(s => s.Odemeler)
                .FirstOrDefault(s => s.Id == id)
                ?? throw new KeyNotFoundException($"Sipariş bulunamadı (Id: {id}).");

            islem(siparis);
            db.SaveChanges();
        }
    }
}
