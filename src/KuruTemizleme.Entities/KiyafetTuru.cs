using KuruTemizleme.Entities.Ortak;

namespace KuruTemizleme.Entities
{
    /// <summary>Gömlek, pantolon, takım elbise gibi giysi türleri.</summary>
    public class KiyafetTuru : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;

        public string? Aciklama { get; set; }

        public ICollection<FiyatTarifesi> Fiyatlar { get; set; } = new List<FiyatTarifesi>();

        public override string ToString() => Ad;
    }
}
