using System.Linq.Expressions;
using KuruTemizleme.Entities.Ortak;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizleme.DataAccess.Repositories
{
    /// <summary>
    /// IRepository'nin Entity Framework Core ile genel uygulaması.
    /// Her işlem kendi kısa ömürlü DbContext'ini açıp kapatır.
    /// Metotlar virtual: özel ihtiyacı olan tablolar (örn. Sipariş) bunları ezebilir (override).
    /// </summary>
    public class EfRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected virtual KuruTemizlemeContext YeniContext() => new KuruTemizlemeContext();

        public virtual List<T> HepsiniGetir()
        {
            using var db = YeniContext();
            return db.Set<T>().AsNoTracking().OrderBy(x => x.Id).ToList();
        }

        public virtual List<T> Filtrele(Expression<Func<T, bool>> kosul)
        {
            using var db = YeniContext();
            return db.Set<T>().AsNoTracking().Where(kosul).OrderBy(x => x.Id).ToList();
        }

        public virtual T? IdIleGetir(int id)
        {
            using var db = YeniContext();
            return db.Set<T>().AsNoTracking().FirstOrDefault(x => x.Id == id);
        }

        public virtual void Ekle(T varlik)
        {
            using var db = YeniContext();
            db.Set<T>().Add(varlik);
            db.SaveChanges();
        }

        public virtual void Guncelle(T varlik)
        {
            using var db = YeniContext();
            db.Set<T>().Update(varlik);
            db.SaveChanges();
        }

        public virtual void Sil(int id)
        {
            using var db = YeniContext();
            var varlik = db.Set<T>().Find(id)
                ?? throw new KeyNotFoundException($"Silinecek kayıt bulunamadı (Id: {id}).");
            db.Set<T>().Remove(varlik);
            db.SaveChanges();
        }
    }
}
