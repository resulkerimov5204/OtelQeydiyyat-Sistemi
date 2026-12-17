using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>Qonaq üçün ödəniş qəbzini göstərir, çap edir və fayla saxlayır.</summary>
    public partial class QebzForm : Form
    {
        private readonly Qonaq qonaq;

        public QebzForm(Qonaq q)
        {
            InitializeComponent();
            qonaq = q;
        }

        private void QebzForm_Load(object sender, EventArgs e)
        {
            Theme.Dugme(btnCap, Theme.Primary);
            Theme.Dugme(btnSaxla, Theme.Info);
            Theme.Dugme(btnBagla, Color.FromArgb(100, 116, 139));

            Ayarlar.FormuTetbiq(this);

            try
            {
                rtbQebz.Font = new Font("Consolas", 10.5F);
            }
            catch
            {
                rtbQebz.Font = new Font("Courier New", 10.5F);
            }

            rtbQebz.Text = QebzMetni();
            rtbQebz.SelectionStart = 0;
            rtbQebz.SelectionLength = 0;
        }

        private string QebzMetni()
        {
            var sb = new StringBuilder();
            string xet = new string('-', 50);

            sb.AppendLine("        " + Dil.T("Otel İdarəetmə Sistemi"));
            sb.AppendLine("              " + Dil.T("QƏBZ"));
            sb.AppendLine(xet);
            sb.AppendLine(Dil.T("Qəbz №:") + " " + qonaq.Id.ToString("0000"));
            sb.AppendLine(Dil.T("Tarix:") + " " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            sb.AppendLine(xet);
            sb.AppendLine(Dil.T("Qonaq:") + " " + qonaq.TamAd);
            sb.AppendLine(Dil.T("Telefon:") + " " + qonaq.Telefon);
            sb.AppendLine(Dil.T("FİN:") + " " + (string.IsNullOrEmpty(qonaq.FinNomresi) ? "-" : qonaq.FinNomresi));
            sb.AppendLine(Dil.T("Otaq:") + " " + qonaq.OtaqNo + " (" + Dil.OtaqTipi(qonaq.OtaqTipi) + ")");
            sb.AppendLine(Dil.T("Giriş:") + " " + qonaq.Giris.ToString("dd.MM.yyyy"));
            sb.AppendLine(Dil.T("Çıxış:") + " " + qonaq.Cixis.ToString("dd.MM.yyyy"));
            sb.AppendLine(Dil.T("Gecə:") + " " + qonaq.Gece);

            var xidmetler = new List<string>();
            if (qonaq.SeherYemeyi) xidmetler.Add(Dil.T("Səhər yeməyi"));
            if (qonaq.GeceYemeyi) xidmetler.Add(Dil.T("Gecə yeməyi"));
            if (qonaq.WiFi) xidmetler.Add("Wi-Fi");

            sb.AppendLine(Dil.T("Xidmətlər:") + " " +
                (xidmetler.Count > 0 ? string.Join(", ", xidmetler) : Dil.T("Yoxdur")));
            sb.AppendLine(xet);
            sb.AppendLine(Dil.T("Ümumi məbləğ:") + " " + qonaq.Mebleg.ToString("0.00") + " AZN");
            sb.AppendLine(Dil.T("Ödənilmiş məbləğ:") + " " + qonaq.Odenilmis.ToString("0.00") + " AZN");
            sb.AppendLine(Dil.T("Qalan borc:") + " " + qonaq.QaliqBorcu.ToString("0.00") + " AZN");
            sb.AppendLine(Dil.T("Ödəniş üsulu:") + " " + Dil.OdenisUsulu(qonaq.OdenisUsulu));
            sb.AppendLine(Dil.T("Status:") + " " + Dil.Status(qonaq.Status));
            sb.AppendLine(xet);
            sb.AppendLine("        " + Dil.T("Təşəkkür edirik!"));
            sb.AppendLine("  " + Dil.T("Hazırladı: Resul Kerimov") + " | 070-827-79-16");

            return sb.ToString();
        }

        private void btnCap_Click(object sender, EventArgs e)
        {
            using (var doc = new PrintDocument())
            {
                doc.DocumentName = Dil.T("Qəbz");
                doc.PrintPage += (s, ev) =>
                {
                    using (var f = new Font("Consolas", 10F))
                    using (var brush = new SolidBrush(Color.Black))
                    {
                        ev.Graphics.DrawString(rtbQebz.Text, f, brush, ev.MarginBounds);
                    }
                    ev.HasMorePages = false;
                };

                using (var preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.Width = 820;
                    preview.Height = 650;
                    preview.StartPosition = FormStartPosition.CenterParent;
                    preview.ShowDialog(this);
                }
            }
        }

        private void btnSaxla_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = Dil.T("Saxla");
                sfd.Filter = "Mətn faylı (*.txt)|*.txt";
                sfd.FileName = "qebz_" + qonaq.Id.ToString("0000") + ".txt";

                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    File.WriteAllText(sfd.FileName, rtbQebz.Text, new UTF8Encoding(true));
                    MessageBox.Show(
                        Dil.T("Qəbz yadda saxlanıldı:") + "\n" + sfd.FileName,
                        Dil.T("Qəbz"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        Dil.T("Fayl yazıla bilmədi:") + " " + ex.Message,
                        Dil.T("Xəta"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnBagla_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
