using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraTabbedMdi;
using KuruTemizleme.UI.Ortak;

namespace KuruTemizleme.UI.Formlar
{
    /// <summary>Şerit (Ribbon) menülü, sekmeli (MDI) ana pencere.</summary>
    public class AnaForm : RibbonForm
    {
        private readonly RibbonControl _ribbon = new();
        private readonly XtraTabbedMdiManager _mdi = new();

        public AnaForm()
        {
            Text = "Kuru Temizleme Otomasyonu";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 700);
            IsMdiContainer = true;

            _ribbon.ShowApplicationButton = DefaultBoolean.False;
            _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
            _ribbon.ShowToolbarCustomizeItem = false;
            _ribbon.ShowExpandCollapseButton = DefaultBoolean.False;

            var sayfa = new RibbonPage("İşlemler");

            var genel = new RibbonPageGroup("Genel") { ShowCaptionButton = false };
            genel.ItemLinks.Add(Buton("Gösterge Paneli", "Chart", Ac<PanoForm>));
            sayfa.Groups.Add(genel);

            var siparis = new RibbonPageGroup("Sipariş") { ShowCaptionButton = false };
            siparis.ItemLinks.Add(Buton("Yeni Sipariş", "Add", YeniSiparis));
            siparis.ItemLinks.Add(Buton("Siparişler", "BO_Order", Ac<SiparislerForm>));
            sayfa.Groups.Add(siparis);

            var musteri = new RibbonPageGroup("Müşteri") { ShowCaptionButton = false };
            musteri.ItemLinks.Add(Buton("Müşteriler", "BO_Customer", Ac<MusterilerForm>));
            sayfa.Groups.Add(musteri);

            var yonetim = new RibbonPageGroup("Yönetim") { ShowCaptionButton = false };
            var fiyat = Buton("Fiyat Tarifesi", "BO_Price", Ac<FiyatTarifesiForm>);
            fiyat.Enabled = Oturum.YoneticiMi; // Fiyatları sadece yönetici değiştirebilir
            yonetim.ItemLinks.Add(fiyat);
            sayfa.Groups.Add(yonetim);

            var yz = new RibbonPageGroup("Yapay Zeka") { ShowCaptionButton = false };
            yz.ItemLinks.Add(Buton("YZ Asistanı", "Lightbulb", Ac<YapayZekaAsistaniForm>));
            sayfa.Groups.Add(yz);

            var oturum = new RibbonPageGroup("Oturum") { ShowCaptionButton = false };
            oturum.ItemLinks.Add(Buton("Çıkış", "Close", Close));
            sayfa.Groups.Add(oturum);

            _ribbon.Pages.Add(sayfa);

            var durumCubugu = new RibbonStatusBar { Ribbon = _ribbon };
            var kullanici = new BarStaticItem { Caption = Oturum.Personel?.KartBilgisi() ?? "" };
            var saat = new BarStaticItem { Caption = DateTime.Now.ToString("dd MMMM yyyy, dddd") };
            _ribbon.Items.AddRange(new BarItem[] { kullanici, saat });
            durumCubugu.ItemLinks.Add(kullanici);
            durumCubugu.ItemLinks.Add(saat);

            Controls.Add(durumCubugu);
            Controls.Add(_ribbon);
            Ribbon = _ribbon;
            StatusBar = durumCubugu;

            _mdi.MdiParent = this;
            Load += (_, _) => Ac<PanoForm>();
        }

        private BarButtonItem Buton(string metin, string ikon, Action tiklama)
        {
            var b = new BarButtonItem(_ribbon.Manager, metin) { RibbonStyle = RibbonItemStyles.Large };
            b.ImageOptions.ImageUri.Uri = ikon;
            b.ItemClick += (_, _) => tiklama();
            return b;
        }

        /// <summary>Formu sekme olarak açar; zaten açıksa öne getirir.</summary>
        public void Ac<T>() where T : Form, new()
        {
            var acik = MdiChildren.OfType<T>().FirstOrDefault();
            if (acik != null)
            {
                acik.Activate();
                return;
            }
            var form = new T { MdiParent = this };
            form.Show();
        }

        private void YeniSiparis()
        {
            using var form = new YeniSiparisForm();
            if (form.ShowDialog(this) == DialogResult.OK)
                TumunuYenile();
        }

        /// <summary>Açık listeleri yeniler (yeni sipariş, ödeme vb. sonrası).</summary>
        public void TumunuYenile()
        {
            foreach (var f in MdiChildren.OfType<IYenilenebilir>())
                f.Yenile();
        }
    }

    /// <summary>Verisi yenilenebilen formlar bu arayüzü uygular.</summary>
    internal interface IYenilenebilir
    {
        void Yenile();
    }
}
