using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.Entities;

namespace KuruTemizleme.UI.Ortak
{
    /// <summary>Oturum açan personel bilgisi.</summary>
    internal static class Oturum
    {
        public static Personel? Personel { get; set; }

        public static bool YoneticiMi => Personel?.Rol == PersonelRol.Yonetici;
    }

    /// <summary>Formlarda tekrar eden işler: mesajlar, hata yakalama, grid ayarları.</summary>
    internal static class Ui
    {
        public static void Uyari(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Bilgi(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static bool Onay(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>İşlemi çalıştırır; iş kuralı ve doğrulama hatalarını kullanıcıya anlamlı mesajla gösterir.</summary>
        public static bool Calistir(Action islem)
        {
            try
            {
                islem();
                return true;
            }
            catch (Exception ex)
            {
                HataGoster(ex);
                return false;
            }
        }

        public static async Task<bool> CalistirAsync(Func<Task> islem)
        {
            try
            {
                await islem();
                return true;
            }
            catch (Exception ex)
            {
                HataGoster(ex);
                return false;
            }
        }

        public static void HataGoster(Exception ex)
        {
            switch (ex)
            {
                case IsKuraliException:
                case ArgumentException:
                    Uyari(ex.Message);
                    break;
                case FileNotFoundException:
                    XtraMessageBox.Show(ex.Message, "Ayar dosyası eksik", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                default:
                    var ic = ex.InnerException != null ? "\n\nAyrıntı: " + ex.InnerException.Message : "";
                    XtraMessageBox.Show("İşlem sırasında beklenmeyen bir hata oluştu:\n" + ex.Message + ic,
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        /// <summary>Yeni bir GridControl + GridView oluşturur ve ortak görünüm ayarlarını uygular.</summary>
        public static (GridControl Grid, GridView View) GridOlustur(bool aramaPaneli = true)
        {
            var grid = new GridControl { Dock = DockStyle.Fill, ShowOnlyPredefinedDetails = true };
            var view = new GridView(grid);
            grid.MainView = view;
            grid.ViewCollection.Add(view);

            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
            view.OptionsFind.AlwaysVisible = aramaPaneli;
            view.OptionsFind.FindNullPrompt = "Aramak için yazın...";
            return (grid, view);
        }

        /// <summary>Veriyi grid'e bağlar; ilk bağlamada sütunları oluşturup biçimlendirir.</summary>
        public static void Bagla<T>(GridControl grid, GridView view, IList<T> veri, params string[] paraAlanlari)
        {
            var ilkKez = grid.DataSource == null && view.Columns.Count == 0;
            var odak = view.FocusedRowHandle;

            grid.DataSource = veri;

            if (ilkKez)
            {
                view.PopulateColumns();
                foreach (var alan in paraAlanlari)
                {
                    var kolon = view.Columns[alan];
                    if (kolon == null) continue;
                    kolon.DisplayFormat.FormatType = FormatType.Numeric;
                    kolon.DisplayFormat.FormatString = "c2";
                }
                foreach (DevExpress.XtraGrid.Columns.GridColumn kolon in view.Columns)
                {
                    if (kolon.ColumnType == typeof(DateTime))
                    {
                        kolon.DisplayFormat.FormatType = FormatType.DateTime;
                        kolon.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                    }
                }
            }

            view.BestFitColumns();
            if (odak >= 0 && odak < view.RowCount)
                view.FocusedRowHandle = odak;
        }

        public static void ExcelAktar(GridControl grid, string dosyaOnEki)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel dosyası (*.xlsx)|*.xlsx",
                FileName = $"{dosyaOnEki}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            Calistir(() =>
            {
                grid.ExportToXlsx(dialog.FileName);
                Bilgi("Liste Excel dosyasına aktarıldı:\n" + dialog.FileName);
            });
        }

        public static SimpleButton Buton(string metin, string ikon, EventHandler tiklama, int genislik = 130)
        {
            var b = new SimpleButton { Text = metin, Width = genislik, Height = 34, Margin = new System.Windows.Forms.Padding(4) };
            b.ImageOptions.ImageUri.Uri = ikon + ";Size16x16";
            b.Click += tiklama;
            return b;
        }

        public static LabelControl Baslik(string metin, float boyut = 14f)
        {
            var l = new LabelControl { Text = metin, AutoSizeMode = LabelAutoSizeMode.Horizontal };
            l.Appearance.Font = new Font("Segoe UI Semibold", boyut);
            return l;
        }
    }

    /// <summary>"Etiket : Kontrol" satırlarından oluşan basit form paneli.</summary>
    internal class AlanPaneli : TableLayoutPanel
    {
        public AlanPaneli(int etiketGenisligi = 110)
        {
            Dock = DockStyle.Fill;
            Padding = new System.Windows.Forms.Padding(8);
            ColumnCount = 2;
            ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, etiketGenisligi));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            AutoScroll = true;
        }

        public T Ekle<T>(string etiket, T kontrol, int yukseklik = 30) where T : Control
        {
            var satir = RowCount;
            RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik + 6));
            Controls.Add(new LabelControl { Text = etiket, Anchor = AnchorStyles.Left }, 0, satir);
            kontrol.Dock = DockStyle.Fill;
            Controls.Add(kontrol, 1, satir);
            RowCount = satir + 1;
            return kontrol;
        }

        public T TamSatir<T>(T kontrol, int yukseklik) where T : Control
        {
            var satir = RowCount;
            RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
            kontrol.Dock = DockStyle.Fill;
            Controls.Add(kontrol, 0, satir);
            SetColumnSpan(kontrol, 2);
            RowCount = satir + 1;
            return kontrol;
        }

        public FlowLayoutPanel ButonSatiri(params Control[] butonlar)
        {
            var akis = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, WrapContents = true };
            akis.Controls.AddRange(butonlar);
            return TamSatir(akis, 46);
        }
    }
}
