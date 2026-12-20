using System.Linq.Expressions;
using KuruTemizleme.Entities.Ortak;

namespace KuruTemizleme.DataAccess.Repositories
{
    /// <summary>
    /// Tüm tablolar için ortak CRUD sözleşmesi (interface + generic).
    /// T sadece BaseEntity'den türeyen sınıflar olabilir (generic kısıt).
    /// </summary>
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> HepsiniGetir();
        List<T> Filtrele(Expression<Func<T, bool>> kosul);
        T? IdIleGetir(int id);
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(int id);
    }
}
