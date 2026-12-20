using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KuruTemizleme.Business.Modeller;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.UI.Ortak;

namespace KuruTemizleme.UI.Formlar
{
    /// <summary>Fiyat tarifesi: sadece "Fiyat" sütunu düzenlenebilir, değişiklik anında kaydedilir.</summary>
    public class FiyatTarifesiForm : XtraForm, IYenilenebilir
    {
        private readonly TanimServisi _servis = new();
        private readonly GridControl _grid;
        private readonly GridView _view;

        public FiyatTarifesiForm()
        {
            Text = "Fiyat Tarifesi";
            (_grid, _view) = Ui.GridOlustur();
            _view.OptionsBehavior.Editable = true;
            _view.OptionsView.ShowGroupPanel = true;
            _view.CellValueChanged += FiyatDegisti;

            var bilgi = new PanelControl { Dock = DockStyle.Top, Height = 48 };
            var lbl = new LabelControl
            {
                Text = "Fiyatı değiştirmek için 'Fiyat' hücresine tıklayıp yeni değeri yazın ve Enter'a basın. " +
                       "Sütun başlığını yukarıdaki alana sürükleyerek gruplayabilirsiniz.",
                Location = new Point(12, 15)
            };
            bilgi.Controls.Add(lbl);
            var excel = Ui.Buton("Excel'e Aktar", "ExportToXLSX", (_, _) => Ui.ExcelAktar(_grid, "FiyatTarifesi"));
            excel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            excel.Location = new Point(bilgi.Width - 140, 6);
            bilgi.Controls.Add(excel);

            Controls.Add(_grid);
            Controls.Add(bilgi);
            Load += (_, _) => Yenile();
        }

        public void Yenile() => Ui.Calistir(() =>
        {
            Ui.Bagla(_grid, _view, _servis.Fiyatlar(), "Fiyat");
            foreach (DevExpress.XtraGrid.Columns.GridColumn kolon in _view.Columns)
                kolon.OptionsColumn.AllowEdit = kolon.FieldName == "Fiyat";
        });

        private void FiyatDegisti(object? sender, CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName != "Fiyat" || _view.GetRow(e.RowHandle) is not FiyatSatiri satir) return;

            var tamam = Ui.Calistir(() => _servis.FiyatGuncelle(satir.Id, satir.Fiyat));
            if (!tamam)
                Yenile(); // Hatalı değeri geri al
        }
    }
}
