using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace KuruTemizleme.Business.YapayZeka
{
    /// <summary>
    /// Google Gemini bulut API'sini HttpClient ile çağıran yapay zeka servisi.
    /// API anahtarı baglanti.json dosyasından okunur (GitHub'a yüklenmez).
    /// </summary>
    public class GeminiYapayZekaServisi : IYapayZekaServisi
    {
        private const string Uc = "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";

        // HttpClient uygulama boyunca tek örnek olarak kullanılır (önerilen kullanım)
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(40) };

        private readonly string _apiAnahtari;
        private readonly string _model;

        public GeminiYapayZekaServisi(string apiAnahtari, string model)
        {
            _apiAnahtari = apiAnahtari;
            _model = model;
        }

        public string Ad => $"Google Gemini ({_model})";

        public Task<string> LekeOnerisiAsync(string kiyafet, string hizmet, string lekeNotu) =>
            SorAsync(
                "Sen 20 yıllık deneyimli bir kuru temizleme ustasısın. Türkçe, kısa ve maddeli yanıt ver. " +
                "En fazla 90 kelime kullan. Biçim: 1) Leke türü tahmini 2) Önerilen işlem/kimyasal 3) Kumaş için risk/uyarı " +
                "4) 'Leke Çıkarma' ek hizmeti önerilir mi (Evet/Hayır + kısa neden).",
                $"Kıyafet: {kiyafet}\nSeçilen hizmet: {hizmet}\nMüşterinin/personelin leke açıklaması: {lekeNotu}");

        public Task<string> MusteriMesajiAsync(string musteriAdi, string siparisNo, string durum, decimal kalanTutar, DateTime tahminiTeslim) =>
            SorAsync(
                "Bir kuru temizleme işletmesi adına müşteriye gönderilecek kısa, nazik ve profesyonel bir SMS/WhatsApp mesajı yaz. " +
                "Türkçe yaz, en fazla 300 karakter olsun, emoji kullanma, sadece mesaj metnini döndür. İşletme adı: 'Kuru Temizleme'.",
                $"Müşteri: {musteriAdi}\nFiş no: {siparisNo}\nSipariş durumu: {durum}\n" +
                $"Ödenmemiş tutar: {kalanTutar:n2} TL\nTahmini teslim: {tahminiTeslim:dd.MM.yyyy}");

        public Task<string> SohbetAsync(string soru, string? isletmeBaglami) =>
            SorAsync(
                "Sen bir kuru temizleme işletmesinin yönetim yazılımındaki asistansın. Türkçe, kısa ve net yanıt ver. " +
                "Leke çıkarma, kumaş bakımı, müşteri iletişimi ve işletme yönetimi konularında yardım et. " +
                "Sayısal sorularda yalnızca verilen işletme verilerini kullan, veri uydurma." +
                (string.IsNullOrWhiteSpace(isletmeBaglami) ? "" : $"\nGüncel işletme verileri: {isletmeBaglami}"),
                soru);

        private async Task<string> SorAsync(string sistemTalimati, string kullaniciMetni) { try { return await SorModelAsync(_model, sistemTalimati, kullaniciMetni); } catch (YapayZekaException ex) when (ex.Message.Contains(" 503 ") || ex.Message.Contains(" 429 ")) { return await SorModelAsync("gemini-3.5-flash-lite", sistemTalimati, kullaniciMetni); } } private async Task<string> SorModelAsync(string model, string sistemTalimati, string kullaniciMetni)
        {
            var govde = new
            {
                systemInstruction = new { parts = new[] { new { text = sistemTalimati } } },
                contents = new[] { new { role = "user", parts = new[] { new { text = kullaniciMetni } } } }
            };

            using var istek = new HttpRequestMessage(HttpMethod.Post, string.Format(Uc, model));
            istek.Headers.Add("x-goog-api-key", _apiAnahtari);
            istek.Content = JsonContent.Create(govde);

            try
            {
                using var yanit = await Http.SendAsync(istek).ConfigureAwait(false);
                var json = await yanit.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (!yanit.IsSuccessStatusCode)
                    throw new YapayZekaException($"Gemini {(int)yanit.StatusCode} hatası döndürdü: {Kisalt(json)}");

                using var belge = JsonDocument.Parse(json);
                var parcalar = belge.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts");

                var sb = new StringBuilder();
                foreach (var p in parcalar.EnumerateArray())
                {
                    if (p.TryGetProperty("text", out var t))
                        sb.Append(t.GetString());
                }

                var sonuc = sb.ToString().Trim();
                if (sonuc.Length == 0)
                    throw new YapayZekaException("Gemini boş yanıt döndürdü.");
                return sonuc;
            }
            catch (YapayZekaException)
            {
                throw;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException
                                          or KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException)
            {
                throw new YapayZekaException("Gemini servisine ulaşılamadı: " + ex.Message, ex);
            }
        }

        private static string Kisalt(string metin) => metin.Length > 200 ? metin[..200] + "..." : metin;
    }
}
