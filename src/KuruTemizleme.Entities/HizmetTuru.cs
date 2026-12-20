using KuruTemizleme.Entities.Ortak;

namespace KuruTemizleme.Entities
{
    /// <summary>Kuru temizleme, ütü, leke çıkarma gibi hizmetler.</summary>
    public class HizmetTuru : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;

        /// <summary>Hizmetin standart olarak kaç günde tamamlandığı.</summary>
        public int IslemSuresiGun { get; set; } = 2;

        public ICollection<FiyatTarifesi> Fiyatlar { get; set; } = new List<FiyatTarifesi>();

        public override string ToString() => Ad;
    }
}
