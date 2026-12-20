namespace KuruTemizleme.Entities.Ortak
{
    /// <summary>
    /// Müşteri ve Personel sınıflarının ortak soyut atası (kalıtım).
    /// Alanlar private tutulur, property'ler üzerinden doğrulanarak atanır (kapsülleme).
    /// </summary>
    public abstract class Kisi : BaseEntity
    {
        private string _ad = string.Empty;
        private string _soyad = string.Empty;
        private string _telefon = string.Empty;

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad boş bırakılamaz.");
                _ad = value.Trim();
            }
        }

        public string Soyad
        {
            get => _soyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Soyad boş bırakılamaz.");
                _soyad = value.Trim();
            }
        }

        /// <summary>Sadece rakamlar saklanır; 10 veya 11 hane olmalıdır.</summary>
        public string Telefon
        {
            get => _telefon;
            set
            {
                var rakamlar = new string((value ?? string.Empty).Where(char.IsDigit).ToArray());
                if (rakamlar.Length < 10 || rakamlar.Length > 11)
                    throw new ArgumentException("Telefon numarası 10 veya 11 haneli olmalıdır.");
                _telefon = rakamlar;
            }
        }

        /// <summary>Veritabanına yazılmaz, sadece hesaplanır.</summary>
        public string AdSoyad => $"{Ad} {Soyad}";

        /// <summary>
        /// Her alt sınıf kendine göre özet bilgi üretir (çok biçimlilik).
        /// </summary>
        public abstract string KartBilgisi();

        public override string ToString() => AdSoyad;
    }
}
