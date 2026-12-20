using KuruTemizleme.Entities.Ortak;

namespace KuruTemizleme.Entities
{
    public class Odeme : BaseEntity
    {
        public int SiparisId { get; set; }
        public Siparis Siparis { get; set; } = null!;

        private decimal _tutar;
        public decimal Tutar
        {
            get => _tutar;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Ödeme tutarı sıfırdan büyük olmalıdır.");
                _tutar = value;
            }
        }

        public OdemeTipi OdemeTipi { get; set; } = OdemeTipi.Nakit;

        public DateTime OdemeTarihi { get; set; } = DateTime.Now;
    }
}
