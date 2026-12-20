using KuruTemizleme.Entities.Ortak;

namespace KuruTemizleme.Entities
{
    public class Personel : Kisi
    {
        public string KullaniciAdi { get; set; } = string.Empty;

        /// <summary>Şifrenin kendisi değil, SHA-256 özeti saklanır.</summary>
        public string SifreHash { get; set; } = string.Empty;

        public PersonelRol Rol { get; set; } = PersonelRol.Calisan;

        public bool Aktif { get; set; } = true;

        /// <summary>Personelin teslim aldığı siparişler.</summary>
        public ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();

        public override string KartBilgisi()
            => $"Personel ({Rol}): {AdSoyad} | Kullanıcı: {KullaniciAdi}";
    }
}
