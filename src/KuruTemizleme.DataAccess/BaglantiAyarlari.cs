using System.Text.Json;

namespace KuruTemizleme.DataAccess
{
    /// <summary>
    /// Veritabanı bağlantı cümlesini kodun içine yazmak yerine dışarıdaki "baglanti.json" dosyasından okur.
    /// Bu dosya .gitignore ile GitHub'a yüklenmez (şifre içerdiği için).
    /// </summary>
    public static class BaglantiAyarlari
    {
        private const string DosyaAdi = "baglanti.json";
        private const string OrtamDegiskeni = "KURUTEMIZLEME_DB";

        private static string? _onbellek;

        public static string BaglantiCumlesi()
        {
            if (_onbellek != null)
                return _onbellek;

            // 1) Ortam değişkeni varsa onu kullan
            var ortam = Environment.GetEnvironmentVariable(OrtamDegiskeni);
            if (!string.IsNullOrWhiteSpace(ortam))
                return _onbellek = ortam;

            // 2) Uygulama klasöründen başlayarak üst klasörlerde baglanti.json ara
            var dosya = DosyayiBul(AppContext.BaseDirectory) ?? DosyayiBul(Directory.GetCurrentDirectory());
            if (dosya == null)
                throw new FileNotFoundException(
                    $"'{DosyaAdi}' bulunamadı. Repo kök klasöründeki 'baglanti.ornek.json' dosyasını " +
                    $"'{DosyaAdi}' adıyla kopyalayıp şifrenizi yazın.");

            using var json = JsonDocument.Parse(File.ReadAllText(dosya));
            var cumle = json.RootElement
                .GetProperty("ConnectionStrings")
                .GetProperty("KuruTemizlemeDb")
                .GetString();

            if (string.IsNullOrWhiteSpace(cumle))
                throw new InvalidOperationException($"'{DosyaAdi}' içinde KuruTemizlemeDb bağlantı cümlesi boş.");

            return _onbellek = cumle;
        }

        private static string? DosyayiBul(string baslangic)
        {
            var klasor = new DirectoryInfo(baslangic);
            while (klasor != null)
            {
                var yol = Path.Combine(klasor.FullName, DosyaAdi);
                if (File.Exists(yol))
                    return yol;
                klasor = klasor.Parent;
            }
            return null;
        }
    }
}
