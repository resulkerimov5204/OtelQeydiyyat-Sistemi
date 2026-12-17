using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>
    /// Hesabatlar formu: tarix aralığı və status üzrə filtr, statistika kartları,
    /// otaq növləri üzrə sütun diaqramı, TXT faylına ixrac və çap önizləməsi.
    /// </summary>
    public partial class HesabatlarForm : Form
    {
        private List<Qonaq> neticeler = new List<Qonaq>();
        private List<KeyValuePair<string, decimal>> chartData = new List<KeyValuePair<string, decimal>>();
        private int printIndex = 0;

        public HesabatlarForm()
        {
            InitializeComponent();
        }

        private void HesabatlarForm_Load(object sender, EventArgs e)
        {
            Theme.GridStill(dgvHesabat);
            Theme.Dugme(btnFiltr, Theme.Primary);
            Theme.Dugme(btnSifirla, Color.FromArgb(100, 116, 139));
            Theme.Dugme(btnIxrac, Theme.Info);
            Theme.Dugme(btnCap, Theme.PrimaryDark);
            Theme.Dugme(btnBagla, Color.FromArgb(100, 116, 139));

            Ayarlar.FormuTetbiq(this);

            cmbStatus.Items.Clear();
            foreach (string s in Dil.StatusSiyahisi()) cmbStatus.Items.Add(s);

            Sifirla();
        }

        private void Sifirla()
        {
            DateTime buGun = DateTime.Today;
            dtpBaslangic.Value = new DateTime(buGun.Year, buGun.Month, 1);
            dtpSon.Value = buGun.AddDays(30);
            cmbStatus.SelectedIndex = 0;
            Filtrle();
        }

        private void Filtrle()
        {
            DateTime bas = dtpBaslangic.Value.Date;
            DateTime son = dtpSon.Value.Date;

            if (son < bas)
            {
                MessageBox.Show(Dil.T("Son tarix başlanğıc tarixindən əvvəl ola bilməz."), Dil.T("Xəbərdarlıq"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = Dil.StatusSecimden(cmbStatus.SelectedIndex);

            neticeler = Veriler.Qonaqlar
                .Where(q => q.Giris.Date <= son && q.Cixis.Date > bas)
                .Where(q => status == "Hamısı" || q.Status == status)
                .OrderBy(q => q.Giris)
                .ThenBy(q => q.Id)
                .ToList();

            GridDoldur();
            Statistika();
            pnlChart.Invalidate();
        }

        private void GridDoldur()
        {
            dgvHesabat.Rows.Clear();

            foreach (var q in neticeler)
            {
                int indeks = dgvHesabat.Rows.Add(
                    q.TamAd,
                    q.FinNomresi,
                    q.OtaqNo,
                    q.Giris.ToString("dd.MM.yyyy"),
                    q.Cixis.ToString("dd.MM.yyyy"),
                    q.Gece,
                    q.Mebleg.ToString("0.00"),
                    Dil.Status(q.Status));

                DataGridViewCell statusHucre = dgvHesabat.Rows[indeks].Cells["colStatus"];
                statusHucre.Style.ForeColor = Theme.StatusRengi(q.Status);
                statusHucre.Style.Font = Ayarlar.CariFont(9F, FontStyle.Bold);
            }

            dgvHesabat.ClearSelection();
            lblNetice.Text = Dil.T("Nəticə:") + " " + neticeler.Count + " " + Dil.T("qeydiyyat");
        }

        private void Statistika()
        {
            int qonaqSayi = neticeler.Count;
            int gece = neticeler.Sum(q => q.Gece);
            decimal gelir = neticeler.Sum(q => q.Mebleg);
            decimal orta = gece > 0 ? gelir / gece : 0m;

            lblKartQonaq.Text = qonaqSayi.ToString();
            lblKartGece.Text = gece.ToString();
            lblKartGelir.Text = gelir.ToString("0.00") + " AZN";
            lblKartOrta.Text = orta.ToString("0.00") + " AZN";

            lblXulase.Text = qonaqSayi == 0
                ? Dil.T("Seçilmiş dövr üzrə məlumat yoxdur.")
                : Dil.T("Seçilmiş dövr üzrə:") + " " + qonaqSayi + " " + Dil.T("qonaq") + ", "
                    + gece + " " + Dil.T("gecə") + ", " + Dil.T("ümumi gəlir") + " "
                    + gelir.ToString("0.00") + " AZN.";

            chartData.Clear();
            string[] tipler = { "Standart", "Lüks", "Ailə" };
            foreach (string tip in tipler)
            {
                decimal cem = neticeler.Where(q => q.OtaqTipi == tip).Sum(q => q.Mebleg);
                chartData.Add(new KeyValuePair<string, decimal>(tip, cem));
            }
        }

        // ===================== DİAQRAM (GDI+) =====================
        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var fTitle = Ayarlar.CariFont(11F, FontStyle.Bold))
            using (var fSmall = Ayarlar.CariFont(8.5F))
            using (var fLabel = Ayarlar.CariFont(9F, FontStyle.Bold))
            using (var fValue = Ayarlar.CariFont(8.5F, FontStyle.Bold))
            using (var dark = new SolidBrush(Theme.TextDark))
            using (var muted = new SolidBrush(Theme.TextMuted))
            {
                g.DrawString(Dil.T("Otaq növləri üzrə gəlir (AZN)"), fTitle, dark, 18, 14);

                int x0 = 56;
                int yTop = 58;
                int plotW = 456;
                int plotH = 250;
                int yBottom = yTop + plotH;

                decimal maxVal = chartData.Count > 0 ? chartData.Max(kv => kv.Value) : 0m;
                decimal chartMax = maxVal <= 0 ? 1m : maxVal;

                using (var gridPen = new Pen(Color.FromArgb(226, 232, 240)))
                using (var axisPen = new Pen(Color.FromArgb(148, 163, 184)))
                {
                    for (int i = 0; i <= 4; i++)
                    {
                        int y = yBottom - (int)(plotH * i / 4.0);
                        g.DrawLine(gridPen, x0, y, x0 + plotW, y);
                        string val = (chartMax * i / 4m).ToString("0");
                        g.DrawString(val, fSmall, muted, 8, y - 8);
                    }
                    g.DrawLine(axisPen, x0, yTop, x0, yBottom);
                    g.DrawLine(axisPen, x0, yBottom, x0 + plotW, yBottom);
                }

                if (maxVal <= 0)
                {
                    g.DrawString(Dil.T("Seçilmiş dövr üzrə məlumat yoxdur."), fLabel, muted, 160, yTop + plotH / 2 - 10);
                    return;
                }

                int barW = 58;
                int gap = (plotW - chartData.Count * barW) / (chartData.Count + 1);

                for (int i = 0; i < chartData.Count; i++)
                {
                    decimal val = chartData[i].Value;
                    int barH = (int)(plotH * (double)(val / chartMax));
                    int bx = x0 + gap + i * (barW + gap);
                    int by = yBottom - barH;

                    if (barH > 0)
                    {
                        var rect = new Rectangle(bx, by, barW, barH);
                        using (var grad = new LinearGradientBrush(rect, Theme.Primary, Theme.PrimaryDark, LinearGradientMode.Vertical))
                        {
                            g.FillRectangle(grad, rect);
                        }
                    }

                    string valStr = val.ToString("0");
                    SizeF sz = g.MeasureString(valStr, fValue);
                    g.DrawString(valStr, fValue, dark, bx + barW / 2 - sz.Width / 2, by - 20);

                    string lbl = Dil.OtaqTipi(chartData[i].Key);
                    SizeF sz2 = g.MeasureString(lbl, fLabel);
                    g.DrawString(lbl, fLabel, muted, bx + barW / 2 - sz2.Width / 2, yBottom + 8);
                }
            }
        }

        // ===================== DÜYMƏLƏR =====================
        private void btnFiltr_Click(object sender, EventArgs e)
        {
            Filtrle();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            Sifirla();
        }

        private void btnIxrac_Click(object sender, EventArgs e)
        {
            if (neticeler.Count == 0)
            {
                MessageBox.Show(Dil.T("İxrac üçün məlumat yoxdur."), Dil.T("Xəbərdarlıq"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = Dil.T("Hesabatı fayla yaz");
                sfd.Filter = "Mətn faylı (*.txt)|*.txt";
                sfd.FileName = "otel_hesabat_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt";

                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    int gece = neticeler.Sum(q => q.Gece);
                    decimal gelir = neticeler.Sum(q => q.Mebleg);

                    var sb = new StringBuilder();
                    sb.AppendLine(Dil.T("OTEL HESABATI"));
                    sb.AppendLine(Dil.T("Dövr:") + " " + dtpBaslangic.Value.ToString("dd.MM.yyyy") + " – " + dtpSon.Value.ToString("dd.MM.yyyy"));
                    sb.AppendLine(Dil.T("Status filtri:") + " " + cmbStatus.Text);
                    sb.AppendLine(new string('-', 110));
                    sb.AppendLine(Dil.T("ID | Qonaq | FIN | Otaq | Tip | Giriş | Çıxış | Gecə | Məbləğ (AZN) | Status"));
                    sb.AppendLine(new string('-', 110));

                    foreach (var q in neticeler)
                    {
                        sb.AppendLine(
                            q.Id + " | " + q.TamAd + " | " + q.FinNomresi + " | " + q.OtaqNo + " | " + Dil.OtaqTipi(q.OtaqTipi) + " | " +
                            q.Giris.ToString("dd.MM.yyyy") + " | " + q.Cixis.ToString("dd.MM.yyyy") + " | " +
                            q.Gece + " | " + q.Mebleg.ToString("0.00") + " | " + Dil.Status(q.Status));
                    }

                    sb.AppendLine(new string('-', 110));
                    sb.AppendLine(Dil.T("Qonaq sayı:") + " " + neticeler.Count);
                    sb.AppendLine(Dil.T("Gecə sayı:") + " " + gece);
                    sb.AppendLine(Dil.T("Ümumi gəlir:") + " " + gelir.ToString("0.00") + " AZN");
                    sb.AppendLine(Dil.T("Orta gecəlik gəlir:") + " " + (gece > 0 ? (gelir / gece).ToString("0.00") : "0.00") + " AZN");
                    sb.AppendLine(Dil.T("Hesabat tarixi:") + " " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));

                    MessageBox.Show(Dil.T("Hesabat fayla yazıldı:") + "\n" + sfd.FileName, Dil.T("İxrac"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(Dil.T("Fayl yazıla bilmədi:") + " " + ex.Message, Dil.T("Xəta"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCap_Click(object sender, EventArgs e)
        {
            if (neticeler.Count == 0)
            {
                MessageBox.Show(Dil.T("Çap üçün məlumat yoxdur."), Dil.T("Xəbərdarlıq"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            printIndex = 0;
            using (var doc = new PrintDocument())
            {
                doc.DocumentName = Dil.T("Otel Hesabatı");
                doc.PrintPage += HesabatPrintPage;

                using (var preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.Width = 900;
                    preview.Height = 700;
                    preview.ShowDialog(this);
                }
            }
        }

        private void HesabatPrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int x = e.MarginBounds.Left;
            int y = e.MarginBounds.Top;

            using (var fTitle = Ayarlar.CariFont(18F, FontStyle.Bold))
            using (var fSub = Ayarlar.CariFont(9.5F))
            using (var fHead = Ayarlar.CariFont(9.5F, FontStyle.Bold))
            using (var fBody = Ayarlar.CariFont(9F))
            using (var dark = new SolidBrush(Theme.TextDark))
            using (var muted = new SolidBrush(Theme.TextMuted))
            using (var linePen = new Pen(Color.FromArgb(148, 163, 184)))
            {
                if (printIndex == 0)
                {
                    g.DrawString(Dil.T("OTEL HESABATI"), fTitle, dark, x, y);
                    y += 40;
                    g.DrawString(Dil.T("Dövr:") + " " + dtpBaslangic.Value.ToString("dd.MM.yyyy") + " – " + dtpSon.Value.ToString("dd.MM.yyyy"), fSub, muted, x, y);
                    y += 22;
                    g.DrawString(Dil.T("Status filtri:") + " " + cmbStatus.Text, fSub, muted, x, y);
                    y += 30;

                    g.DrawString(Dil.T("Qonaq"), fHead, dark, x, y);
                    g.DrawString(Dil.T("FIN"), fHead, dark, x + 150, y);
                    g.DrawString(Dil.T("Otaq"), fHead, dark, x + 215, y);
                    g.DrawString(Dil.T("Giriş"), fHead, dark, x + 260, y);
                    g.DrawString(Dil.T("Çıxış"), fHead, dark, x + 340, y);
                    g.DrawString(Dil.T("Gecə"), fHead, dark, x + 420, y);
                    g.DrawString(Dil.T("Məbləğ"), fHead, dark, x + 460, y);
                    g.DrawString(Dil.T("Status"), fHead, dark, x + 540, y);
                    y += 22;
                    g.DrawLine(linePen, x, y, e.MarginBounds.Right, y);
                    y += 8;
                }

                while (printIndex < neticeler.Count)
                {
                    if (y > e.MarginBounds.Bottom - 90)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    Qonaq q = neticeler[printIndex];
                    g.DrawString(q.TamAd, fBody, dark, x, y);
                    g.DrawString(q.FinNomresi, fBody, dark, x + 150, y);
                    g.DrawString(q.OtaqNo, fBody, dark, x + 215, y);
                    g.DrawString(q.Giris.ToString("dd.MM.yyyy"), fBody, dark, x + 260, y);
                    g.DrawString(q.Cixis.ToString("dd.MM.yyyy"), fBody, dark, x + 340, y);
                    g.DrawString(q.Gece.ToString(), fBody, dark, x + 420, y);
                    g.DrawString(q.Mebleg.ToString("0.00"), fBody, dark, x + 460, y);
                    g.DrawString(Dil.Status(q.Status), fBody, dark, x + 540, y);
                    y += 22;
                    printIndex++;
                }

                y += 8;
                g.DrawLine(linePen, x, y, e.MarginBounds.Right, y);
                y += 12;

                int gece = neticeler.Sum(q => q.Gece);
                decimal gelir = neticeler.Sum(q => q.Mebleg);
                g.DrawString(
                    Dil.T("Qonaq sayı:") + " " + neticeler.Count + "    "
                    + Dil.T("Gecə sayı:") + " " + gece + "    "
                    + Dil.T("Ümumi gəlir:") + " " + gelir.ToString("0.00") + " AZN",
                    fHead, dark, x, y);

                e.HasMorePages = false;
            }
        }

        private void btnBagla_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
