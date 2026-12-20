using System.Text.Json;

namespace KuruTemizleme.DataAccess
{
    /// <summary>
    /// Gizli ayarları (veritabanı şifresi, yapay zeka API anahtarı) kodun içine yazmak yerine
    /// dışarıdaki "baglanti.json" dosyasından okur. Bu dosya .gitignore ile GitHub'a yüklenmez.
    /// </summary>
    public static class BaglantiAyarlari
    {
        private const string DosyaAdi = "baglanti.json";
        private const string OrtamDegiskeni = "KURUTEMIZLEME_DB";

        private static readonly object Kilit = new();
        private static JsonDocument? _belge;
        private static bool _arandi;

        public static string BaglantiCumlesi()
        {
            var ortam = Environment.GetEnvironmentVariable(OrtamDegiskeni);
            if (!string.IsNullOrWhiteSpace(ortam))
                return ortam;

            if (Belge() == null)
                throw new FileNotFoundException(
                    $"'{DosyaAdi}' bulunamadı. Repo kök klasöründeki 'baglanti.ornek.json' dosyasını " +
                    $"'{DosyaAdi}' adıyla kopyalayıp şifrenizi yazın.");

            var cumle = Oku("ConnectionStrings", "KuruTemizlemeDb");
            if (string.IsNullOrWhiteSpace(cumle))
                throw new InvalidOperationException($"'{DosyaAdi}' içinde KuruTemizlemeDb bağlantı cümlesi boş.");

            return cumle;
        }

        /// <summary>baglanti.json içinden { "bolum": { "anahtar": "deger" } } değerini okur; yoksa null döner.</summary>
        public static string? Oku(string bolum, string anahtar)
        {
            var belge = Belge();
            if (belge == null)
                return null;

            if (belge.RootElement.TryGetProperty(bolum, out var b) &&
                b.ValueKind == JsonValueKind.Object &&
                b.TryGetProperty(anahtar, out var d) &&
                d.ValueKind == JsonValueKind.String)
            {
                return d.GetString();
            }
            return null;
        }

        private static JsonDocument? Belge()
        {
            lock (Kilit)
            {
                if (_arandi)
                    return _belge;

                _arandi = true;
                var dosya = DosyayiBul(AppContext.BaseDirectory) ?? DosyayiBul(Directory.GetCurrentDirectory());
                if (dosya != null)
                    _belge = JsonDocument.Parse(File.ReadAllText(dosya));
                return _belge;
            }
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
