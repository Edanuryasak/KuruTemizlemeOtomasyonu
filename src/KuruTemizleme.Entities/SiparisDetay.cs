using KuruTemizleme.Entities.Ortak;

namespace KuruTemizleme.Entities
{
    /// <summary>Siparişin her bir satırı: hangi giysiye hangi hizmet, kaç adet.</summary>
    public class SiparisDetay : BaseEntity
    {
        public int SiparisId { get; set; }
        public Siparis Siparis { get; set; } = null!;

        public int KiyafetTuruId { get; set; }
        public KiyafetTuru KiyafetTuru { get; set; } = null!;

        public int HizmetTuruId { get; set; }
        public HizmetTuru HizmetTuru { get; set; } = null!;

        private int _adet = 1;
        public int Adet
        {
            get => _adet;
            set
            {
                if (value < 1)
                    throw new ArgumentException("Adet en az 1 olmalıdır.");
                _adet = value;
            }
        }

        /// <summary>Sipariş anındaki fiyat saklanır; tarife sonradan değişse de sipariş etkilenmez.</summary>
        public decimal BirimFiyat { get; set; }

        /// <summary>Giysideki leke/hasar açıklaması (yapay zeka önerisi bu alana göre üretilecek).</summary>
        public string? LekeNotu { get; set; }

        public decimal AraToplam => Adet * BirimFiyat;
    }
}
