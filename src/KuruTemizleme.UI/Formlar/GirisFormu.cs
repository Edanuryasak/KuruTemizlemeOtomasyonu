using DevExpress.XtraEditors;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.UI.Ortak;

namespace KuruTemizleme.UI.Formlar
{
    public class GirisFormu : XtraForm
    {
        private readonly TextEdit _kullanici = new();
        private readonly TextEdit _sifre = new();

        public GirisFormu()
        {
            Text = "Kuru Temizleme Otomasyonu - Giriş";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(420, 280);

            _sifre.Properties.UseSystemPasswordChar = true;
            _kullanici.Properties.NullValuePrompt = "Kullanıcı adı";
            _sifre.Properties.NullValuePrompt = "Şifre";

            var panel = new AlanPaneli(100);
            panel.TamSatir(Ui.Baslik("🧺 Kuru Temizleme Otomasyonu", 15f), 50);
            panel.Ekle("Kullanıcı adı", _kullanici);
            panel.Ekle("Şifre", _sifre);

            var giris = Ui.Buton("Giriş Yap", "Apply", (_, _) => GirisYap());
            var iptal = Ui.Buton("Çıkış", "Close", (_, _) => { DialogResult = DialogResult.Cancel; Close(); });
            panel.ButonSatiri(giris, iptal);

            var ipucu = new LabelControl { Text = "İlk giriş: admin / admin123" };
            ipucu.Appearance.ForeColor = Color.Gray;
            panel.TamSatir(ipucu, 26);

            Controls.Add(panel);
            AcceptButton = giris;
            Shown += (_, _) => _kullanici.Focus();
        }

        private void GirisYap()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var basarili = Ui.Calistir(() =>
                {
                    Oturum.Personel = new GirisServisi().GirisYap(_kullanici.Text, _sifre.Text);
                });

                if (basarili)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    _sifre.Text = "";
                    _sifre.Focus();
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
