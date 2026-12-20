using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.DataAccess.Repositories;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Servisler
{
    public class MusteriServisi
    {
        private readonly IRepository<Musteri> _repo = new EfRepository<Musteri>();
        private readonly IRepository<Siparis> _siparisRepo = new EfRepository<Siparis>();

        public List<Musteri> Listele() =>
            _repo.HepsiniGetir().OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();

        /// <summary>Id = 0 ise yeni kayıt ekler, değilse mevcut kaydı günceller.</summary>
        public void Kaydet(Musteri musteri)
        {
            if (!string.IsNullOrWhiteSpace(musteri.Eposta) && !musteri.Eposta.Contains('@'))
                throw new IsKuraliException("E-posta adresi geçerli değil.");

            var telefon = musteri.Telefon;
            var id = musteri.Id;
            if (_repo.Filtrele(m => m.Telefon == telefon && m.Id != id).Any())
                throw new IsKuraliException("Bu telefon numarasıyla kayıtlı başka bir müşteri var.");

            if (musteri.Id == 0)
            {
                _repo.Ekle(musteri);
                return;
            }

            var mevcut = _repo.IdIleGetir(musteri.Id)
                ?? throw new IsKuraliException("Güncellenecek müşteri bulunamadı.");

            mevcut.Ad = musteri.Ad;
            mevcut.Soyad = musteri.Soyad;
            mevcut.Telefon = musteri.Telefon;
            mevcut.Adres = musteri.Adres;
            mevcut.Eposta = musteri.Eposta;
            _repo.Guncelle(mevcut);
        }

        public void Sil(int id)
        {
            if (_siparisRepo.Filtrele(s => s.MusteriId == id).Any())
                throw new IsKuraliException(
                    "Bu müşterinin kayıtlı siparişleri var, silinemez.\nÖnce siparişleri iptal edin veya müşteriyi pasif bırakın.");

            _repo.Sil(id);
        }
    }
}
