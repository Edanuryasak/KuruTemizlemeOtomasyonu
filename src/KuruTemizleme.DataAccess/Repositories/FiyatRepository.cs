using KuruTemizleme.Entities;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizleme.DataAccess.Repositories
{
    /// <summary>Fiyat tarifesini kıyafet ve hizmet adlarıyla birlikte getirir.</summary>
    public class FiyatRepository : EfRepository<FiyatTarifesi>
    {
        public override List<FiyatTarifesi> HepsiniGetir()
        {
            using var db = YeniContext();
            return db.FiyatTarifeleri
                .AsNoTracking()
                .Include(f => f.KiyafetTuru)
                .Include(f => f.HizmetTuru)
                .OrderBy(f => f.KiyafetTuru.Ad)
                .ThenBy(f => f.HizmetTuru.Ad)
                .ToList();
        }
    }
}
