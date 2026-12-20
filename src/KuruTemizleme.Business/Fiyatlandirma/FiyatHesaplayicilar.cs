namespace KuruTemizleme.Business.Fiyatlandirma
{
    /// <summary>Standart sipariş: fiyat değişmez, hizmetin normal süresi uygulanır.</summary>
    public class StandartFiyatHesaplayici : IFiyatHesaplayici
    {
        public virtual string Aciklama => "Standart";

        public virtual decimal Hesapla(decimal araToplam) => Math.Round(araToplam, 2);

        public virtual int TeslimSuresi(int standartGun) => Math.Max(1, standartGun);
    }

    /// <summary>
    /// Ekspres sipariş: Standart hesaplayıcıdan kalıtım alır, metotları ezer (override).
    /// Fiyat %50 artar, teslim süresi yarıya iner.
    /// </summary>
    public class EkspresFiyatHesaplayici : StandartFiyatHesaplayici
    {
        public const decimal EkUcretOrani = 0.50m;

        public override string Aciklama => "Ekspres (+%50, yarı süre)";

        public override decimal Hesapla(decimal araToplam) =>
            Math.Round(base.Hesapla(araToplam) * (1 + EkUcretOrani), 2);

        public override int TeslimSuresi(int standartGun) =>
            Math.Max(1, (int)Math.Ceiling(standartGun / 2.0));
    }

    /// <summary>Siparişin türüne göre doğru hesaplayıcıyı üretir (fabrika).</summary>
    public static class FiyatHesaplayiciFabrikasi
    {
        public static IFiyatHesaplayici Olustur(bool ekspres) =>
            ekspres ? new EkspresFiyatHesaplayici() : new StandartFiyatHesaplayici();
    }
}
