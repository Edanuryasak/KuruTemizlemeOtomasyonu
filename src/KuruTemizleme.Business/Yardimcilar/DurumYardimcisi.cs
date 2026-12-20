using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Yardimcilar
{
    /// <summary>Enum değerlerine Türkçe açıklama ve iş akışı ekleyen uzantı (extension) metotları.</summary>
    public static class DurumYardimcisi
    {
        public static string Aciklama(this SiparisDurumu durum) => durum switch
        {
            SiparisDurumu.TeslimAlindi => "Teslim Alındı",
            SiparisDurumu.Temizleniyor => "Temizleniyor",
            SiparisDurumu.Hazir => "Hazır",
            SiparisDurumu.TeslimEdildi => "Teslim Edildi",
            SiparisDurumu.IptalEdildi => "İptal Edildi",
            _ => durum.ToString()
        };

        /// <summary>Siparişin bir sonraki aşaması; son aşamadaysa null.</summary>
        public static SiparisDurumu? Sonraki(this SiparisDurumu durum) => durum switch
        {
            SiparisDurumu.TeslimAlindi => SiparisDurumu.Temizleniyor,
            SiparisDurumu.Temizleniyor => SiparisDurumu.Hazir,
            SiparisDurumu.Hazir => SiparisDurumu.TeslimEdildi,
            _ => null
        };

        public static bool AktifMi(this SiparisDurumu durum) =>
            durum != SiparisDurumu.TeslimEdildi && durum != SiparisDurumu.IptalEdildi;

        public static string Aciklama(this OdemeTipi tip) => tip switch
        {
            OdemeTipi.Nakit => "Nakit",
            OdemeTipi.KrediKarti => "Kredi Kartı",
            OdemeTipi.Havale => "Havale / EFT",
            _ => tip.ToString()
        };
    }
}
