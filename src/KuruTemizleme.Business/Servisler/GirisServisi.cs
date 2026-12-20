using System.Security.Cryptography;
using System.Text;
using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.DataAccess.Repositories;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Servisler
{
    public class GirisServisi
    {
        private readonly IRepository<Personel> _personelRepo;

        public GirisServisi() : this(new EfRepository<Personel>()) { }

        // Repository dışarıdan da verilebilir (test edilebilirlik için)
        public GirisServisi(IRepository<Personel> personelRepo) => _personelRepo = personelRepo;

        public Personel GirisYap(string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
                throw new IsKuraliException("Kullanıcı adı ve şifre boş bırakılamaz.");

            var ad = kullaniciAdi.Trim();
            var personel = _personelRepo.Filtrele(p => p.KullaniciAdi == ad && p.Aktif).FirstOrDefault();

            if (personel == null || personel.SifreHash != SifreHashle(sifre))
                throw new IsKuraliException("Kullanıcı adı veya şifre hatalı.");

            return personel;
        }

        /// <summary>Şifreyi SHA-256 ile özetler; veritabanında şifrenin kendisi değil bu özet saklanır.</summary>
        public static string SifreHashle(string sifre) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sifre))).ToLowerInvariant();
    }
}
