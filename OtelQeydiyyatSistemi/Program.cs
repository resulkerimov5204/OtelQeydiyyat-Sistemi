using System;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Məlumatlar proqram başlayanda fayldan oxunur.
            // İlk işə salınmada nümunə qeydiyyatlar avtomatik yaradılır.
            Veriler.Yukle();
            Ayarlar.Yukle();

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new MainForm());
                }
            }
        }
    }
}
