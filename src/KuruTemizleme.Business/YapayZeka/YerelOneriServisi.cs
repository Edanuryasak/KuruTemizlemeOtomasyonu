using System.Globalization;
using System.Text;

namespace KuruTemizleme.Business.YapayZeka
{
    /// <summary>
    /// İnternet veya API anahtarı yokken devreye giren, anahtar kelimeye dayalı yerel öneri motoru.
    /// Uygulamanın yapay zeka ekranları her koşulda çalışmaya devam eder.
    /// </summary>
    public class YerelOneriServisi : IYapayZekaServisi
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        // Anahtar kelime -> (leke türü, önerilen işlem, uyarı)
        private static readonly Dictionary<string, (string Tur, string Islem, string Uyari)> LekeKurallari = new()
        {
            ["kahve"] = ("Tanin lekesi (kahve)", "Soğuk suyla tamponlama, tanin sökücü ön işlem, ardından normal yıkama/kuru temizleme.", "Sıcak su ve ütü lekeyi sabitler."),
            ["çay"] = ("Tanin lekesi (çay)", "Soğuk su + tanin sökücü ön işlem.", "Sıcak uygulamadan kaçının."),
            ["şarap"] = ("Tanin/boya lekesi (şarap)", "Tanin sökücü, gerekirse oksijenli ağartıcı (renk testi yapılarak).", "Renkli kumaşta önce gizli bölgede test edin."),
            ["yağ"] = ("Yağ lekesi", "Solvent bazlı ön işlem, ardından kuru temizleme.", "Su bazlı işlem yağı yayabilir."),
            ["mürekkep"] = ("Mürekkep lekesi", "Alkol bazlı leke sökücüyle tamponlama, kuru temizleme.", "Ovalamayın, leke yayılır."),
            ["kan"] = ("Protein lekesi (kan)", "Soğuk su + enzimli leke sökücü.", "Sıcak su proteini pişirip kalıcı yapar."),
            ["ruj"] = ("Makyaj/yağlı boya lekesi", "Solvent ön işlem, ardından deterjanlı işlem.", "Lekeyi dıştan içe doğru temizleyin."),
            ["makyaj"] = ("Makyaj lekesi", "Solvent ön işlem, ardından deterjanlı işlem.", "Fondöten yağlı olabilir, önce solvent."),
            ["çim"] = ("Bitki/klorofil lekesi", "Enzimli leke sökücü, sonra alkol bazlı tamponlama.", "Yünlü kumaşta enzim kullanmayın."),
            ["ter"] = ("Ter/deodorant lekesi", "Asidik ön işlem (sirke çözeltisi), ardından yıkama.", "Sararmış bölgede ağartıcıya dikkat."),
            ["pas"] = ("Pas lekesi", "Pas sökücü (oksalik asit bazlı) profesyonel uygulama.", "Klorlu ağartıcı pası kalıcı yapar."),
            ["sakız"] = ("Sakız", "Buzla sertleştirip kazıma, kalıntıya solvent.", "Isı uygulamayın."),
            ["boya"] = ("Boya lekesi", "Su bazlı boyada su+deterjan, yağlı boyada solvent.", "Kurumuş boyada kumaş hasarı riski var."),
            ["çikolata"] = ("Kombine leke (yağ + protein)", "Önce solvent, sonra enzimli ön işlem.", "Sıcak su kullanmayın.")
        };

        public string Ad => "Yerel öneri motoru (çevrimdışı)";

        public Task<string> LekeOnerisiAsync(string kiyafet, string hizmet, string lekeNotu)
        {
            var metin = (lekeNotu ?? "").ToLower(Tr);
            var bulunan = LekeKurallari.Where(k => metin.Contains(k.Key)).Select(k => k.Value).ToList();

            var sb = new StringBuilder();
            if (bulunan.Count == 0)
            {
                sb.AppendLine("1) Leke türü: Açıklamadan belirlenemedi.");
                sb.AppendLine("2) Öneri: Genel ön leke işlemi + seçilen hizmet. Leke türünü müşteriye sorun.");
                sb.AppendLine("3) Uyarı: Bilinmeyen lekeye ısı uygulamayın.");
                sb.Append("4) Leke Çıkarma ek hizmeti: Leke belirginse Evet.");
            }
            else
            {
                sb.AppendLine("1) Leke türü: " + string.Join(", ", bulunan.Select(b => b.Tur)));
                sb.AppendLine("2) Öneri: " + string.Join(" ", bulunan.Select(b => b.Islem)));
                sb.AppendLine("3) Uyarı: " + string.Join(" ", bulunan.Select(b => b.Uyari)));
                sb.Append(hizmet.Contains("Leke", StringComparison.OrdinalIgnoreCase)
                    ? "4) Leke Çıkarma hizmeti zaten seçili."
                    : "4) Leke Çıkarma ek hizmeti: Evet, önerilir.");
            }

            if (kiyafet.Contains("Gelinlik", StringComparison.OrdinalIgnoreCase))
                sb.Append("\nNot: Gelinlikte işlem öncesi müşteriden yazılı onay alın.");

            return Task.FromResult(sb.ToString());
        }

        public Task<string> MusteriMesajiAsync(string musteriAdi, string siparisNo, string durum, decimal kalanTutar, DateTime tahminiTeslim)
        {
            var odeme = kalanTutar > 0 ? $" Ödenecek tutar: {kalanTutar:n2} TL." : "";
            var mesaj = durum == "Hazır"
                ? $"Sayın {musteriAdi}, {siparisNo} numaralı siparişiniz hazırdır. Mesai saatlerimizde teslim alabilirsiniz.{odeme} İyi günler dileriz. - Kuru Temizleme"
                : $"Sayın {musteriAdi}, {siparisNo} numaralı siparişinizin durumu: {durum}. Tahmini teslim tarihi: {tahminiTeslim:dd.MM.yyyy}.{odeme} - Kuru Temizleme";
            return Task.FromResult(mesaj);
        }

        public Task<string> SohbetAsync(string soru, string? isletmeBaglami)
        {
            var s = (soru ?? "").ToLower(Tr);
            if (LekeKurallari.Keys.Any(k => s.Contains(k)))
                return LekeOnerisiAsync("Genel", "-", soru ?? "");

            if ((s.Contains("özet") || s.Contains("bugün") || s.Contains("kaç")) && !string.IsNullOrWhiteSpace(isletmeBaglami))
                return Task.FromResult("İşletme özeti: " + isletmeBaglami);

            return Task.FromResult(
                "Yerel modda yalnızca leke soruları ve işletme özeti yanıtlanabiliyor. " +
                "Tam yapay zeka yanıtları için baglanti.json dosyasına Gemini API anahtarı ekleyin.");
        }
    }
}
