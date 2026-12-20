using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KuruTemizleme.Business.Modeller;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Business.YapayZeka;
using KuruTemizleme.Business.Yardimcilar;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Ortak;

namespace KuruTemizleme.UI.Formlar
{
    /// <summary>Sipariş listesi, kalem detayları, durum takibi, ödeme ve YZ müşteri mesajı.</summary>
    public class SiparislerForm : XtraForm, IYenilenebilir
    {
        private readonly SiparisServisi _servis = new();
        private readonly GridControl _grid;
        private readonly GridView _view;
        private readonly GridControl _detayGrid;
        private readonly GridView _detayView;
        private readonly CheckEdit _sadeceAktif = new() { Text = "Sadece aktif siparişler", Checked = true, Width = 200 };

        public SiparislerForm()
        {
            Text = "Siparişler";
            (_grid, _view) = Ui.GridOlustur();
            (_detayGrid, _detayView) = Ui.GridOlustur(aramaPaneli: false);
            _view.FocusedRowChanged += (_, _) => DetaylariGoster();
            _view.RowStyle += SatirRengi;
            _sadeceAktif.CheckedChanged += (_, _) => Yenile();

            var araclar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(4) };
            araclar.Controls.AddRange(new Control[]
            {
                Ui.Buton("Yeni Sipariş", "Add", (_, _) => YeniSiparis()),
                Ui.Buton("Durumu İlerlet", "Next", (_, _) => DurumIlerlet(), 140),
                Ui.Buton("Ödeme Al", "Currency", (_, _) => OdemeAl()),
                Ui.Buton("İptal Et", "Cancel", (_, _) => IptalEt(), 110),
                Ui.Buton("YZ Müşteri Mesajı", "Mail", async (_, _) => await MusteriMesaji(), 160),
                Ui.Buton("Excel'e Aktar", "ExportToXLSX", (_, _) => Ui.ExcelAktar(_grid, "Siparisler")),
                Ui.Buton("Yazdır", "Print", (_, _) => _grid.ShowRibbonPrintPreview(), 100),
                Ui.Buton("Yenile", "Refresh", (_, _) => Yenile(), 100),
                _sadeceAktif
            });

            var bolme = new SplitContainerControl
            {
                Dock = DockStyle.Fill,
                Horizontal = false,
                SplitterPosition = 420
            };
            bolme.Panel1.Controls.Add(_grid);
            var detayBaslik = new GroupControl { Text = "Siparişin kalemleri", Dock = DockStyle.Fill };
            detayBaslik.Controls.Add(_detayGrid);
            bolme.Panel2.Controls.Add(detayBaslik);

            Controls.Add(bolme);
            Controls.Add(araclar);
            Load += (_, _) => Yenile();
        }

        private SiparisSatiri? Secili => _view.GetFocusedRow() as SiparisSatiri;

        public void Yenile() => Ui.Calistir(() =>
        {
            Ui.Bagla(_grid, _view, _servis.Listele(_sadeceAktif.Checked), "Toplam", "Odenen", "Kalan");
            DetaylariGoster();
        });

        private void DetaylariGoster()
        {
            var s = Secili;
            Ui.Bagla(_detayGrid, _detayView, s == null ? new List<DetaySatiri>() : _servis.Detaylar(s.Id),
                     "BirimFiyat", "AraToplam");
        }

        private void SatirRengi(object? sender, RowStyleEventArgs e)
        {
            if (e.RowHandle < 0 || _view.GetRow(e.RowHandle) is not SiparisSatiri s) return;
            if (s.Gecikmis) { e.Appearance.BackColor = Color.MistyRose; e.HighPriority = true; }
            else if (s.DurumKodu == SiparisDurumu.Hazir) { e.Appearance.BackColor = Color.Honeydew; e.HighPriority = true; }
            else if (s.DurumKodu == SiparisDurumu.IptalEdildi) { e.Appearance.ForeColor = Color.Gray; }
        }

        private bool SeciliVarMi()
        {
            if (Secili != null) return true;
            Ui.Uyari("Önce listeden bir sipariş seçin.");
            return false;
        }

        private void YeniSiparis()
        {
            using var form = new YeniSiparisForm();
            if (form.ShowDialog(this) == DialogResult.OK)
                (MdiParent as AnaForm)?.TumunuYenile();
        }

        private void DurumIlerlet()
        {
            if (!SeciliVarMi()) return;
            var s = Secili!;
            var sonraki = s.DurumKodu.Sonraki();
            if (sonraki == null)
            {
                Ui.Uyari($"'{s.Durum}' durumundaki sipariş ilerletilemez.");
                return;
            }
            if (!Ui.Onay($"{s.SiparisNo}: '{s.Durum}' → '{sonraki.Value.Aciklama()}' olarak değiştirilsin mi?")) return;

            if (Ui.Calistir(() => _servis.DurumIlerlet(s.Id)))
                (MdiParent as AnaForm)?.TumunuYenile();
        }

        private void OdemeAl()
        {
            if (!SeciliVarMi()) return;
            var s = Secili!;
            using var form = new OdemeFormu(s);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            if (Ui.Calistir(() => _servis.OdemeAl(s.Id, form.Tutar, form.Tip)))
            {
                Ui.Bilgi($"{form.Tutar:c2} ödeme alındı.");
                (MdiParent as AnaForm)?.TumunuYenile();
            }
        }

        private void IptalEt()
        {
            if (!SeciliVarMi()) return;
            var s = Secili!;
            if (!Ui.Onay($"{s.SiparisNo} numaralı sipariş iptal edilsin mi?")) return;
            if (Ui.Calistir(() => _servis.IptalEt(s.Id)))
                (MdiParent as AnaForm)?.TumunuYenile();
        }

        private async Task MusteriMesaji()
        {
            if (!SeciliVarMi()) return;
            var s = Secili!;
            var yz = YapayZekaFabrikasi.Olustur();
            UseWaitCursor = true;
            try
            {
                await Ui.CalistirAsync(async () =>
                {
                    var mesaj = await yz.MusteriMesajiAsync(s.Musteri, s.SiparisNo, s.Durum, s.Kalan, s.TahminiTeslim);
                    Clipboard.SetText(mesaj);
                    XtraMessageBox.Show(mesaj + "\n\n(Mesaj panoya kopyalandı - " + yz.Ad + ")",
                        "Yapay Zeka - Müşteri Mesajı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                });
            }
            finally
            {
                UseWaitCursor = false;
            }
        }
    }

    /// <summary>Ödeme tutarı ve tipini alan küçük pencere.</summary>
    internal class OdemeFormu : XtraForm
    {
        private readonly SpinEdit _tutar = new();
        private readonly ComboBoxEdit _tip = new();

        public decimal Tutar => _tutar.Value;
        public OdemeTipi Tip => (OdemeTipi)_tip.SelectedIndex;

        public OdemeFormu(SiparisSatiri s)
        {
            Text = $"Ödeme Al - {s.SiparisNo}";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(400, 230);

            _tutar.Properties.IsFloatValue = true;
            _tutar.Properties.MinValue = 0;
            _tutar.Properties.MaxValue = Math.Max(0, s.Kalan);
            _tutar.Value = Math.Max(0, s.Kalan);

            _tip.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            foreach (OdemeTipi t in Enum.GetValues<OdemeTipi>())
                _tip.Properties.Items.Add(t.Aciklama());
            _tip.SelectedIndex = 0;

            var panel = new AlanPaneli(100);
            panel.TamSatir(new LabelControl { Text = $"{s.Musteri} | Toplam: {s.Toplam:c2} | Kalan: {s.Kalan:c2}" }, 34);
            panel.Ekle("Tutar", _tutar);
            panel.Ekle("Ödeme tipi", _tip);
            var tamam = Ui.Buton("Ödemeyi Kaydet", "Apply", (_, _) =>
            {
                if (Tutar <= 0) { Ui.Uyari("Tutar sıfırdan büyük olmalı."); return; }
                DialogResult = DialogResult.OK;
            }, 150);
            panel.ButonSatiri(tamam, Ui.Buton("Vazgeç", "Cancel", (_, _) => DialogResult = DialogResult.Cancel, 100));
            Controls.Add(panel);
            AcceptButton = tamam;
        }
    }
}
