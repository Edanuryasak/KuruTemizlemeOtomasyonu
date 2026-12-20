using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KuruTemizleme.Business.Modeller;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.UI.Ortak;

namespace KuruTemizleme.UI.Formlar
{
    /// <summary>Gösterge paneli: özet kartlar + dikkat gerektiren siparişler.</summary>
    public class PanoForm : XtraForm, IYenilenebilir
    {
        private readonly SiparisServisi _servis = new();
        private readonly FlowLayoutPanel _kartlar = new() { Dock = DockStyle.Top, Height = 140, Padding = new Padding(10) };
        private readonly GridControl _grid;
        private readonly GridView _view;

        public PanoForm()
        {
            Text = "Gösterge Paneli";
            (_grid, _view) = Ui.GridOlustur(aramaPaneli: false);
            _view.RowStyle += SatirRengi;

            var baslik = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            var lbl = Ui.Baslik("Bugün ilgilenilmesi gereken siparişler (geciken / hazır bekleyen)", 12f);
            lbl.Location = new Point(12, 14);
            baslik.Controls.Add(lbl);
            var yenile = Ui.Buton("Yenile", "Refresh", (_, _) => Yenile(), 100);
            yenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            yenile.Location = new Point(baslik.Width - 112, 8);
            baslik.Controls.Add(yenile);

            Controls.Add(_grid);
            Controls.Add(baslik);
            Controls.Add(_kartlar);

            Load += (_, _) => Yenile();
        }

        public void Yenile()
        {
            Ui.Calistir(() =>
            {
                var o = _servis.PanoOzeti();
                _kartlar.Controls.Clear();
                _kartlar.Controls.Add(Kart("Aktif Sipariş", o.AktifSiparis.ToString(), Color.FromArgb(0, 120, 212)));
                _kartlar.Controls.Add(Kart("Hazır Bekleyen", o.HazirBekleyen.ToString(), Color.FromArgb(16, 137, 62)));
                _kartlar.Controls.Add(Kart("Geciken", o.Geciken.ToString(), Color.FromArgb(196, 43, 28)));
                _kartlar.Controls.Add(Kart("Bugün Alınan", o.BugunAlinan.ToString(), Color.FromArgb(135, 100, 184)));
                _kartlar.Controls.Add(Kart("Bugünkü Tahsilat", o.BugunTahsilat.ToString("c2"), Color.FromArgb(202, 80, 16)));
                _kartlar.Controls.Add(Kart("Toplam Alacak", o.ToplamAlacak.ToString("c2"), Color.FromArgb(96, 94, 92)));
                _kartlar.Controls.Add(Kart("Müşteri", o.ToplamMusteri.ToString(), Color.FromArgb(0, 153, 188)));

                Ui.Bagla(_grid, _view, _servis.DikkatGerektirenler(), "Toplam", "Odenen", "Kalan");
            });
        }

        private static Control Kart(string baslik, string deger, Color renk)
        {
            var p = new Panel { Width = 190, Height = 110, BackColor = renk, Margin = new Padding(6) };
            var b = new LabelControl { Text = baslik, Location = new Point(12, 10) };
            b.Appearance.ForeColor = Color.White;
            b.Appearance.Font = new Font("Segoe UI", 10f);
            var d = new LabelControl { Text = deger, Location = new Point(12, 40) };
            d.Appearance.ForeColor = Color.White;
            d.Appearance.Font = new Font("Segoe UI Semibold", 22f);
            p.Controls.Add(b);
            p.Controls.Add(d);
            return p;
        }

        private void SatirRengi(object? sender, RowStyleEventArgs e)
        {
            if (e.RowHandle < 0 || _view.GetRow(e.RowHandle) is not SiparisSatiri s) return;
            e.Appearance.BackColor = s.Gecikmis ? Color.MistyRose : Color.Honeydew;
            e.HighPriority = true;
        }
    }
}
