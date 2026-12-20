namespace KuruTemizleme.Entities
{
    /// <summary>Siparişin yaşam döngüsü.</summary>
    public enum SiparisDurumu
    {
        TeslimAlindi = 0,
        Temizleniyor = 1,
        Hazir = 2,
        TeslimEdildi = 3,
        IptalEdildi = 4
    }

    public enum OdemeTipi
    {
        Nakit = 0,
        KrediKarti = 1,
        Havale = 2
    }

    public enum PersonelRol
    {
        Yonetici = 0,
        Calisan = 1
    }
}
