using KuruTemizleme.Entities.Ortak;

namespace KuruTemizleme.Entities
{
    /// <summary>
    /// Hangi giysi türüne hangi hizmetin kaç TL olduğunu tutar.
    /// KiyafetTuru ile HizmetTuru arasındaki çoka-çok ilişkiyi fiyat bilgisiyle kurar.
    /// </summary>
    public class FiyatTarifesi : BaseEntity
    {
        public int KiyafetTuruId { get; set; }
        public KiyafetTuru KiyafetTuru { get; set; } = null!;

        public int HizmetTuruId { get; set; }
        public HizmetTuru HizmetTuru { get; set; } = null!;

        private decimal _fiyat;
        public decimal Fiyat
        {
            get => _fiyat;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Fiyat sıfırdan büyük olmalıdır.");
                _fiyat = value;
            }
        }
    }
}
