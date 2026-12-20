using KuruTemizleme.DataAccess;

namespace KuruTemizleme.Business.YapayZeka
{
    /// <summary>
    /// Önce asıl (bulut) servisi dener; hata olursa yedek (yerel) servise geçer.
    /// Her iki servis de aynı arayüzü uyguladığı için birbirinin yerine kullanılabilir.
    /// </summary>
    public class YedekliYapayZekaServisi : IYapayZekaServisi
    {
        private readonly IYapayZekaServisi _asil;
        private readonly IYapayZekaServisi _yedek;

        public YedekliYapayZekaServisi(IYapayZekaServisi asil, IYapayZekaServisi yedek)
        {
            _asil = asil;
            _yedek = yedek;
        }

        public string Ad => _asil.Ad;

        /// <summary>Son çağrıda yedek servise geçildiyse nedeni (arayüzde bilgi olarak gösterilir).</summary>
        public string? SonHata { get; private set; }

        public Task<string> LekeOnerisiAsync(string kiyafet, string hizmet, string lekeNotu) =>
            Dene(s => s.LekeOnerisiAsync(kiyafet, hizmet, lekeNotu));

        public Task<string> MusteriMesajiAsync(string musteriAdi, string siparisNo, string durum, decimal kalanTutar, DateTime tahminiTeslim) =>
            Dene(s => s.MusteriMesajiAsync(musteriAdi, siparisNo, durum, kalanTutar, tahminiTeslim));

        public Task<string> SohbetAsync(string soru, string? isletmeBaglami) =>
            Dene(s => s.SohbetAsync(soru, isletmeBaglami));

        private async Task<string> Dene(Func<IYapayZekaServisi, Task<string>> islem)
        {
            try
            {
                SonHata = null;
                try { return await islem(_asil); } catch (YapayZekaException) { await Task.Delay(1500); return await islem(_asil); }
            }
            catch (YapayZekaException ex)
            {
                SonHata = ex.Message;
                var yedekYanit = await islem(_yedek);
                return "[Bulut servisine ulaşılamadı, yerel öneri gösteriliyor]\n" + yedekYanit;
            }
        }
    }

    /// <summary>Ayarlara göre uygun yapay zeka servisini oluşturur.</summary>
    public static class YapayZekaFabrikasi
    {
        public const string VarsayilanModel = "gemini-3.8-flash";

        public static IYapayZekaServisi Olustur()
        {
            var anahtar = BaglantiAyarlari.Oku("YapayZeka", "GeminiApiKey");
            var model = BaglantiAyarlari.Oku("YapayZeka", "Model");

            if (string.IsNullOrWhiteSpace(anahtar) || anahtar.StartsWith("BURAYA", StringComparison.OrdinalIgnoreCase))
                return new YerelOneriServisi();

            return new YedekliYapayZekaServisi(
                new GeminiYapayZekaServisi(anahtar.Trim(), string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model.Trim()),
                new YerelOneriServisi());
        }
    }
}
