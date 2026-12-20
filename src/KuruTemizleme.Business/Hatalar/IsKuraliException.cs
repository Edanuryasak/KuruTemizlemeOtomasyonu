namespace KuruTemizleme.Business.Hatalar
{
    /// <summary>
    /// İş kuralı ihlallerinde fırlatılan özel istisna (örn. "siparişi olan müşteri silinemez").
    /// Arayüz bu istisnayı yakalayıp mesajını kullanıcıya uyarı olarak gösterir.
    /// </summary>
    public class IsKuraliException : Exception
    {
        public IsKuraliException(string mesaj) : base(mesaj) { }

        public IsKuraliException(string mesaj, Exception icHata) : base(mesaj, icHata) { }
    }
}
