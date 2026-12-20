using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Ortak;

namespace KuruTemizleme.UI.Formlar
{
    /// <summary>Müşteri ekle / listele / güncelle / sil (CRUD) ekranı.</summary>
    public class MusterilerForm : XtraForm, IYenilenebilir
    {
        private readonly MusteriServisi _servis = new();
        private readonly GridControl _grid;
        private readonly GridView _view;

        private readonly TextEdit _ad = new();
        private readonly TextEdit _soyad = new();
        private readonly TextEdit _telefon = new();
        private readonly TextEdit _eposta = new();
        private readonly MemoEdit _adres = new();
        private readonly LabelControl _mod = new();
        private int _seciliId;

        public MusterilerForm()
        {
            Text = "Müşteriler";
            (_grid, _view) = Ui.GridOlustur();

            // Entity'deki koleksiyon/hesaplanan alanlar yerine istediğimiz sütunlar
            _view.Columns.AddVisible("Id", "No").Width = 50;
            _view.Columns.AddVisible("Ad", "Ad");
            _view.Columns.AddVisible("Soyad", "Soyad");
            _view.Columns.AddVisible("Telefon", "Telefon");
            _view.Columns.AddVisible("Eposta", "E-posta");
            _view.Columns.AddVisible("Adres", "Adres");
            var kayit = _view.Columns.AddVisible("OlusturmaTarihi", "Kayıt Tarihi");
            kayit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            kayit.DisplayFormat.FormatString = "dd.MM.yyyy";
            _view.FocusedRowChanged += (_, _) => SeciliyiDoldur();
            _view.DoubleClick += (_, _) => SeciliyiDoldur();

            _telefon.Properties.NullValuePrompt = "05xx xxx xx xx";
            _telefon.Properties.MaxLength = 16;
            _eposta.Properties.NullValuePrompt = "ornek@mail.com";
            _mod.Appearance.Font = new Font("Segoe UI Semibold", 11f);

            var panel = new AlanPaneli(80);
            panel.TamSatir(_mod, 32);
            panel.Ekle("Ad *", _ad);
            panel.Ekle("Soyad *", _soyad);
            panel.Ekle("Telefon *", _telefon);
            panel.Ekle("E-posta", _eposta);
            panel.Ekle("Adres", _adres, 70);
            panel.ButonSatiri(
                Ui.Buton("Kaydet", "Save", (_, _) => Kaydet(), 110),
                Ui.Buton("Yeni / Temizle", "New", (_, _) => Temizle(), 130));
            panel.ButonSatiri(
                Ui.Buton("Sil", "Delete", (_, _) => Sil(), 110),
                Ui.Buton("Excel'e Aktar", "ExportToXLSX", (_, _) => Ui.ExcelAktar(_grid, "Musteriler"), 130));

            var sag = new GroupControl { Text = "Müşteri Bilgileri", Dock = DockStyle.Right, Width = 360 };
            sag.Controls.Add(panel);

            Controls.Add(_grid);
            Controls.Add(sag);

            Load += (_, _) => { Yenile(); Temizle(); };
        }

        public void Yenile() => Ui.Calistir(() =>
        {
            _grid.DataSource = _servis.Listele();
            _view.BestFitColumns();
        });

        private void SeciliyiDoldur()
        {
            if (_view.GetFocusedRow() is not Musteri m) return;
            _seciliId = m.Id;
            _ad.Text = m.Ad;
            _soyad.Text = m.Soyad;
            _telefon.Text = m.Telefon;
            _eposta.Text = m.Eposta;
            _adres.Text = m.Adres;
            _mod.Text = $"Düzenleniyor: {m.AdSoyad}";
        }

        private void Temizle()
        {
            _seciliId = 0;
            _ad.Text = _soyad.Text = _eposta.Text = _adres.Text = "";
            _telefon.Text = "";
            _mod.Text = "Yeni müşteri";
            _ad.Focus();
        }

        private void Kaydet()
        {
            var basarili = Ui.Calistir(() =>
            {
                // Property'lerdeki doğrulama (boş ad, hatalı telefon) burada ArgumentException fırlatır
                var musteri = new Musteri
                {
                    Id = _seciliId,
                    Ad = _ad.Text,
                    Soyad = _soyad.Text,
                    Telefon = _telefon.Text,
                    Eposta = string.IsNullOrWhiteSpace(_eposta.Text) ? null : _eposta.Text.Trim(),
                    Adres = string.IsNullOrWhiteSpace(_adres.Text) ? null : _adres.Text.Trim()
                };
                _servis.Kaydet(musteri);
            });

            if (!basarili) return;
            Ui.Bilgi(_seciliId == 0 ? "Müşteri eklendi." : "Müşteri güncellendi.");
            Yenile();
            Temizle();
        }

        private void Sil()
        {
            if (_seciliId == 0)
            {
                Ui.Uyari("Önce listeden bir müşteri seçin.");
                return;
            }
            if (!Ui.Onay($"{_ad.Text} {_soyad.Text} silinsin mi?")) return;

            if (Ui.Calistir(() => _servis.Sil(_seciliId)))
            {
                Yenile();
                Temizle();
            }
        }
    }
}
