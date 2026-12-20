namespace KuruTemizleme.Entities.Ortak
{
    /// <summary>
    /// Tüm varlıkların ortak atası. Her tabloda bulunan Id ve kayıt tarihini tek yerde toplar.
    /// Soyut (abstract) olduğu için tek başına nesnesi oluşturulamaz.
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}
