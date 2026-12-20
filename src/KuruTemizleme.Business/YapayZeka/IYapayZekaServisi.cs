namespace KuruTemizleme.Business.YapayZeka
{
    /// <summary>
    /// Uygulamanın yapay zeka özellikleri için ortak sözleşme.
    /// Bulut (Gemini) ve yerel (kural tabanlı) servisler bu arayüzü uygular;
    /// arayüz katmanı hangisinin çalıştığını bilmek zorunda değildir (çok biçimlilik).
    /// </summary>
    public interface IYapayZekaServisi
    {
        /// <summary>Ekranda gösterilecek servis adı.</summary>
        string Ad { get; }

        /// <summary>Giysi, hizmet ve leke açıklamasına göre temizleme önerisi üretir.</summary>
        Task<string> LekeOnerisiAsync(string kiyafet, string hizmet, string lekeNotu);

        /// <summary>Müşteriye gönderilecek bilgilendirme mesajı (SMS/WhatsApp) yazar.</summary>
        Task<string> MusteriMesajiAsync(string musteriAdi, string siparisNo, string durum, decimal kalanTutar, DateTime tahminiTeslim);

        /// <summary>İşletme verilerini bağlam olarak kullanarak serbest soruyu yanıtlar.</summary>
        Task<string> SohbetAsync(string soru, string? isletmeBaglami);
    }

    /// <summary>Yapay zeka servisine ulaşılamadığında fırlatılır.</summary>
    public class YapayZekaException : Exception
    {
        public YapayZekaException(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
    }
}
