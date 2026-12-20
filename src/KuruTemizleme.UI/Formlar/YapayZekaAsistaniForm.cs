using DevExpress.XtraEditors;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Business.YapayZeka;
using KuruTemizleme.UI.Ortak;

namespace KuruTemizleme.UI.Formlar
{
    /// <summary>
    /// Soru-cevap asistanı. İşletmenin güncel özet verileri (gösterge paneli) bağlam olarak
    /// yapay zekaya gönderilir; böylece "bugün kaç sipariş var?" gibi sorular da yanıtlanır.
    /// </summary>
    public class YapayZekaAsistaniForm : XtraForm
    {
        private readonly IYapayZekaServisi _yz = YapayZekaFabrikasi.Olustur();
        private readonly SiparisServisi _siparis = new();
        private readonly MemoEdit _gecmis = new() { Dock = DockStyle.Fill };
        private readonly TextEdit _soru = new() { Dock = DockStyle.Fill };
        private readonly SimpleButton _sor;

        public YapayZekaAsistaniForm()
        {
            Text = "Yapay Zeka Asistanı";
            _gecmis.Properties.ReadOnly = true;
            _gecmis.Properties.ScrollBars = ScrollBars.Vertical;
            _gecmis.Properties.Appearance.Font = new Font("Segoe UI", 11f);
            _soru.Properties.NullValuePrompt = "Sorunuzu yazın ve Enter'a basın...";
            _soru.KeyDown += async (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                await Sor(_soru.Text);
            };

            var ust = new PanelControl { Dock = DockStyle.Top, Height = 56 };
            var baslik = Ui.Baslik($"Asistan: {_yz.Ad}", 12f);
            baslik.Location = new Point(12, 16);
            ust.Controls.Add(baslik);

            var hizli = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(4) };
            hizli.Controls.Add(Ui.Buton("Bugünün özeti", "Chart", async (_, _) => await Sor("Bugünün işletme özetini çıkar ve öncelikli yapılacakları maddeler halinde yaz."), 150));
            hizli.Controls.Add(Ui.Buton("Kahve lekesi", "Lightbulb", async (_, _) => await Sor("Beyaz pamuklu gömlekte kahve lekesi nasıl çıkarılır?"), 140));
            hizli.Controls.Add(Ui.Buton("Kampanya mesajı", "Mail", async (_, _) => await Sor("Müşterilere gönderilecek kısa bir kış sezonu mont/kaban temizleme kampanya mesajı yaz."), 170));
            hizli.Controls.Add(Ui.Buton("Temizle", "Clear", (_, _) => _gecmis.Text = "", 110));

            _sor = Ui.Buton("Sor", "Find", async (_, _) => await Sor(_soru.Text), 90);
            var alt = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 46, ColumnCount = 2, Padding = new Padding(4) };
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            alt.Controls.Add(_soru, 0, 0);
            alt.Controls.Add(_sor, 1, 0);

            Controls.Add(_gecmis);
            Controls.Add(alt);
            Controls.Add(hizli);
            Controls.Add(ust);

            Ekle("Asistan", "Merhaba! Leke çıkarma, müşteri mesajları veya işletmenin bugünkü durumu hakkında soru sorabilirsiniz.");
        }

        private async Task Sor(string soru)
        {
            if (string.IsNullOrWhiteSpace(soru)) return;
            Ekle("Siz", soru.Trim());
            _soru.Text = "";
            _sor.Enabled = false;
            UseWaitCursor = true;
            try
            {
                await Ui.CalistirAsync(async () =>
                {
                    var baglam = _siparis.PanoOzeti().MetinOzeti();
                    var yanit = await _yz.SohbetAsync(soru, baglam);
                    Ekle("Asistan", yanit);
                });
            }
            finally
            {
                _sor.Enabled = true;
                UseWaitCursor = false;
                _soru.Focus();
            }
        }

        private void Ekle(string kim, string metin)
        {
            _gecmis.Text += $"{(_gecmis.Text.Length > 0 ? Environment.NewLine + Environment.NewLine : "")}[{DateTime.Now:HH:mm}] {kim}:{Environment.NewLine}{metin.Replace("\n", Environment.NewLine)}";
            _gecmis.SelectionStart = _gecmis.Text.Length;
            _gecmis.ScrollToCaret();
        }
    }
}
