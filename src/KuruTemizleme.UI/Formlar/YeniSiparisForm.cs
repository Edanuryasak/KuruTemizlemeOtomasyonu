using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KuruTemizleme.Business.Modeller;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Business.YapayZeka;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Ortak;

namespace KuruTemizleme.UI.Formlar
{
    /// <summary>Yeni sipariş: müşteri seçimi, kalem ekleme, YZ leke önerisi, toplam hesaplama.</summary>
    public class YeniSiparisForm : XtraForm
    {
        private readonly TanimServisi _tanim = new();
        private readonly SiparisServisi _siparis = new();
        private readonly MusteriServisi _musteri = new();
        private readonly IYapayZekaServisi _yz = YapayZekaFabrikasi.Olustur();

        private readonly LookUpEdit _musteriSec = new();
        private readonly CheckEdit _ekspres = new() { Text = "Ekspres sipariş (+%50 ücret, yarı sürede teslim)" };
        private readonly MemoEdit _notlar = new();

        private readonly LookUpEdit _kiyafet = new();
        private readonly LookUpEdit _hizmet = new();
        private readonly SpinEdit _adet = new();
        private readonly TextEdit _leke = new();
        private readonly LabelControl _birimFiyat = new() { Text = "Birim fiyat: -" };
        private readonly MemoEdit _oneri = new();
        private readonly SimpleButton _oneriButonu;

        private readonly BindingList<KalemSatiri> _kalemler = new();
        private readonly GridControl _grid;
        private readonly GridView _view;
        private readonly LabelControl _toplam = new();

        public YeniSiparisForm()
        {
            Text = "Yeni Sipariş";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1000, 720);
            MinimumSize = new Size(900, 650);

            // --- Üst: müşteri bilgileri
            LookUpAyarla(_musteriSec, "AdSoyad", ("AdSoyad", "Müşteri"), ("Telefon", "Telefon"));
            _musteriSec.Properties.NullText = "Müşteri seçin (yazarak arayabilirsiniz)...";
            _musteriSec.Properties.SearchMode = SearchMode.AutoFilter;
            _ekspres.CheckedChanged += (_, _) => ToplamiGuncelle();

            var ust = new AlanPaneli(110);
            ust.Ekle("Müşteri *", _musteriSec);
            ust.Ekle("", _ekspres);
            ust.Ekle("Notlar", _notlar, 44);
            var ustKutu = new GroupControl { Text = "Sipariş Bilgileri", Dock = DockStyle.Top, Height = 170 };
            ustKutu.Controls.Add(ust);

            // --- Orta: kalem ekleme + YZ önerisi
            LookUpAyarla(_kiyafet, "Ad", ("Ad", "Kıyafet"));
            LookUpAyarla(_hizmet, "Ad", ("Ad", "Hizmet"), ("IslemSuresiGun", "Süre (gün)"));
            _kiyafet.EditValueChanged += (_, _) => BirimFiyatiGoster();
            _hizmet.EditValueChanged += (_, _) => BirimFiyatiGoster();
            _adet.Properties.IsFloatValue = false;
            _adet.Properties.MinValue = 1;
            _adet.Properties.MaxValue = 100;
            _adet.Value = 1;
            _leke.Properties.NullValuePrompt = "örn. beyaz yakada kahve lekesi, koltuk altında sararma";
            _oneri.Properties.ReadOnly = true;
            _oneri.Properties.NullValuePrompt = "Leke açıklaması yazıp 'YZ Leke Önerisi'ne basın.";

            var kalemPanel = new AlanPaneli(110);
            kalemPanel.Ekle("Kıyafet *", _kiyafet);
            kalemPanel.Ekle("Hizmet *", _hizmet);
            kalemPanel.Ekle("Adet", _adet);
            kalemPanel.Ekle("Leke / Not", _leke);
            kalemPanel.TamSatir(_birimFiyat, 26);
            _oneriButonu = Ui.Buton("YZ Leke Önerisi", "Lightbulb", async (_, _) => await LekeOnerisi(), 160);
            kalemPanel.ButonSatiri(Ui.Buton("Kalemi Ekle", "Add", (_, _) => KalemEkle(), 130), _oneriButonu);

            var oneriKutu = new GroupControl { Text = $"Yapay Zeka Önerisi ({_yz.Ad})", Dock = DockStyle.Fill };
            oneriKutu.Controls.Add(_oneri);
            _oneri.Dock = DockStyle.Fill;

            var kalemKutu = new GroupControl { Text = "Kalem Ekle", Dock = DockStyle.Left, Width = 520 };
            kalemKutu.Controls.Add(kalemPanel);

            var orta = new PanelControl { Dock = DockStyle.Top, Height = 270 };
            orta.Controls.Add(oneriKutu);
            orta.Controls.Add(kalemKutu);

            // --- Alt: kalem listesi + toplam
            (_grid, _view) = Ui.GridOlustur(aramaPaneli: false);
            _grid.DataSource = _kalemler;
            foreach (var (alan, baslik) in new[] { ("Kiyafet", "K\u0131yafet"), ("Hizmet", "Hizmet"), ("Adet", "Adet"), ("BirimFiyat", "Birim Fiyat"), ("Tutar", "Tutar"), ("LekeNotu", "Leke / Not") }) _view.Columns.AddVisible(alan, baslik);
            foreach (var alan in new[] { "BirimFiyat", "Tutar" })
            {
                _view.Columns[alan].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                _view.Columns[alan].DisplayFormat.FormatString = "c2";
            }
            var listeKutu = new GroupControl { Text = "Sipariş Kalemleri", Dock = DockStyle.Fill };
            listeKutu.Controls.Add(_grid);

            _toplam.Appearance.Font = new Font("Segoe UI Semibold", 14f);
            var alt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(6) };
            var kaydet = Ui.Buton("Siparişi Kaydet", "Save", (_, _) => Kaydet(), 160);
            alt.Controls.Add(Ui.Buton("Vazgeç", "Cancel", (_, _) => { DialogResult = DialogResult.Cancel; Close(); }, 100));
            alt.Controls.Add(kaydet);
            alt.Controls.Add(Ui.Buton("Seçili Kalemi Sil", "Delete", (_, _) => KalemSil(), 160));
            alt.Controls.Add(_toplam);

            Controls.Add(listeKutu);
            Controls.Add(alt);
            Controls.Add(orta);
            Controls.Add(ustKutu);

            Load += (_, _) => VerileriYukle();
            ToplamiGuncelle();
        }

        private static void LookUpAyarla(LookUpEdit edit, string gorunen, params (string Alan, string Baslik)[] kolonlar)
        {
            edit.Properties.DisplayMember = gorunen;
            edit.Properties.ValueMember = "Id";
            edit.Properties.NullText = "Seçiniz...";
            foreach (var k in kolonlar)
                edit.Properties.Columns.Add(new LookUpColumnInfo(k.Alan, k.Baslik));
        }

        private void VerileriYukle() => Ui.Calistir(() =>
        {
            _musteriSec.Properties.DataSource = _musteri.Listele();
            _kiyafet.Properties.DataSource = _tanim.KiyafetTurleri();
            _hizmet.Properties.DataSource = _tanim.HizmetTurleri();
        });

        private void BirimFiyatiGoster()
        {
            if (_kiyafet.EditValue is int k && _hizmet.EditValue is int h)
            {
                try { _birimFiyat.Text = $"Birim fiyat: {_tanim.FiyatGetir(k, h):c2}"; }
                catch (Exception ex) { _birimFiyat.Text = ex.Message; }
            }
            else
            {
                _birimFiyat.Text = "Birim fiyat: -";
            }
        }

        private async Task LekeOnerisi()
        {
            if (string.IsNullOrWhiteSpace(_leke.Text))
            {
                Ui.Uyari("Önce 'Leke / Not' alanına lekeyi tarif edin.");
                return;
            }

            _oneriButonu.Enabled = false;
            _oneri.Text = "Yapay zeka düşünüyor...";
            try
            {
                await Ui.CalistirAsync(async () =>
                {
                    var yanit = await _yz.LekeOnerisiAsync(_kiyafet.Text, _hizmet.Text, _leke.Text); if (_yz is YedekliYapayZekaServisi y && y.SonHata != null) yanit += "\n\n(Neden: " + y.SonHata + ")"; _oneri.Text = yanit.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
                });
            }
            finally
            {
                _oneriButonu.Enabled = true;
            }
        }

        private void KalemEkle()
        {
            Ui.Calistir(() =>
            {
                if (_kiyafet.EditValue is not int k || _hizmet.EditValue is not int h)
                    throw new ArgumentException("Kıyafet ve hizmet seçin.");

                _kalemler.Add(new KalemSatiri
                {
                    KiyafetTuruId = k,
                    HizmetTuruId = h,
                    Kiyafet = _kiyafet.Text,
                    Hizmet = _hizmet.Text,
                    Adet = (int)_adet.Value,
                    BirimFiyat = _tanim.FiyatGetir(k, h),
                    LekeNotu = _leke.Text.Trim()
                });

                _adet.Value = 1;
                _leke.Text = "";
                _oneri.Text = "";
                _view.BestFitColumns();
                ToplamiGuncelle();
            });
        }

        private void KalemSil()
        {
            if (_view.GetFocusedRow() is KalemSatiri satir)
            {
                _kalemler.Remove(satir);
                ToplamiGuncelle();
            }
        }

        private List<SiparisKalemi> Kalemler() => _kalemler.Select(x => new SiparisKalemi
        {
            KiyafetTuruId = x.KiyafetTuruId,
            HizmetTuruId = x.HizmetTuruId,
            Adet = x.Adet,
            BirimFiyat = x.BirimFiyat,
            LekeNotu = x.LekeNotu
        }).ToList();

        private void ToplamiGuncelle()
        {
            var toplam = _siparis.OnizlemeToplam(Kalemler(), _ekspres.Checked);
            _toplam.Text = $"Toplam: {toplam:c2}" + (_ekspres.Checked ? "  (ekspres dahil)" : "") + "   ";
        }

        private void Kaydet()
        {
            Siparis? yeni = null;
            var basarili = Ui.Calistir(() =>
            {
                var musteriId = _musteriSec.EditValue is int m ? m : 0;
                yeni = _siparis.Olustur(musteriId, Oturum.Personel?.Id, _ekspres.Checked, _notlar.Text, Kalemler());
            });

            if (!basarili || yeni == null) return;

            Ui.Bilgi($"Sipariş kaydedildi.\n\nFiş No: {yeni.SiparisNo}\nToplam: {yeni.ToplamTutar:c2}\n" +
                     $"Tahmini teslim: {yeni.TahminiTeslimTarihi:dd.MM.yyyy}");
            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>Kaydedilmeden önce ekranda tutulan kalem.</summary>
        public class KalemSatiri
        {
            [Browsable(false)] public int KiyafetTuruId { get; init; }
            [Browsable(false)] public int HizmetTuruId { get; init; }
            [DisplayName("Kıyafet")] public string Kiyafet { get; init; } = "";
            [DisplayName("Hizmet")] public string Hizmet { get; init; } = "";
            [DisplayName("Adet")] public int Adet { get; init; }
            [DisplayName("Birim Fiyat")] public decimal BirimFiyat { get; init; }
            [DisplayName("Tutar")] public decimal Tutar => Adet * BirimFiyat;
            [DisplayName("Leke / Not")] public string LekeNotu { get; init; } = "";
        }
    }
}
