namespace KuruTemizleme.Business.Fiyatlandirma
{
    /// <summary>
    /// Sipariş tutarını ve teslim süresini hesaplayan strateji arayüzü.
    /// Standart ve ekspres siparişler bu arayüzü farklı şekilde uygular (çok biçimlilik).
    /// </summary>
    public interface IFiyatHesaplayici
    {
        string Aciklama { get; }

        /// <summary>Kalemlerin ara toplamından sipariş toplamını hesaplar.</summary>
        decimal Hesapla(decimal araToplam);

        /// <summary>Hizmetin standart süresinden (gün) siparişin teslim süresini hesaplar.</summary>
        int TeslimSuresi(int standartGun);
    }
}
