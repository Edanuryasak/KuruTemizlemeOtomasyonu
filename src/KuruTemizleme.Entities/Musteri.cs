using KuruTemizleme.Entities.Ortak;

namespace KuruTemizleme.Entities
{
    public class Musteri : Kisi
    {
        public string? Adres { get; set; }

        public string? Eposta { get; set; }

        /// <summary>Bir müşterinin birden çok siparişi olabilir (1-N ilişki).</summary>
        public ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();

        public override string KartBilgisi()
            => $"Müşteri: {AdSoyad} | Tel: {Telefon} | Sipariş sayısı: {Siparisler.Count}";
    }
}
