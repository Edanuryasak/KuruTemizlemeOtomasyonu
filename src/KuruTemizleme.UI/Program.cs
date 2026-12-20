using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using KuruTemizleme.UI.Formlar;
using KuruTemizleme.UI.Ortak;

namespace KuruTemizleme.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Tarih ve para birimi (₺) Türkçe gösterilsin
            var tr = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = tr;
            CultureInfo.DefaultThreadCurrentUICulture = tr;
            Thread.CurrentThread.CurrentCulture = tr;
            Thread.CurrentThread.CurrentUICulture = tr;

            ApplicationConfiguration.Initialize();

            // DevExpress görünüm ayarları
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10f);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            // Yakalanmamış hatalar uygulamayı çökertmesin, kullanıcıya gösterilsin
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => Ui.HataGoster(e.Exception);

            using (var giris = new GirisFormu())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new AnaForm());
        }
    }
}
