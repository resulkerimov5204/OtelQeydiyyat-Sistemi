using System;
using System.Drawing;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>
    /// Otaqların vizual xəritəsi: boş, dolu və bu gün çıxış edəcək otaqlar.
    /// Boş otağa kliklədikdə həmin otaq üçün qeydiyyat formu açılır.
    /// </summary>
    public partial class OtaqlarForm : Form
    {
        public OtaqlarForm()
        {
            InitializeComponent();
        }

        private void OtaqlarForm_Load(object sender, EventArgs e)
        {
            Theme.Dugme(btnYenile, Theme.Info);
            Theme.Dugme(btnQeydiyyat, Theme.Primary);

            Ayarlar.FormuTetbiq(this);
            OdalariQur();
        }

        private void OdalariQur()
        {
            while (pnlRooms.Controls.Count > 0)
            {
                Control kohne = pnlRooms.Controls[0];
                pnlRooms.Controls.Remove(kohne);
                kohne.Dispose();
            }

            int sutun = 4;
            int setir = Math.Max(1, (Veriler.Otaqlar.Count + sutun - 1) / sutun);
            int kenar = 20;
            int araliq = 16;
            int w = (pnlRooms.ClientSize.Width - 2 * kenar - (sutun - 1) * araliq) / sutun;
            int h = (pnlRooms.ClientSize.Height - 2 * kenar - (setir - 1) * araliq) / setir;

            int bos = 0;
            int dolu = 0;

            for (int i = 0; i < Veriler.Otaqlar.Count; i++)
            {
                Otaq o = Veriler.Otaqlar[i];
                Qonaq q = Veriler.OtaqdaQalan(o.Nomre);
                bool buGunCixir = q != null && q.Cixis.Date == DateTime.Today;

                var b = new Button();
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Cursor = Cursors.Hand;
                b.Font = Ayarlar.CariFont(9.5F, FontStyle.Bold);
                b.TextAlign = ContentAlignment.MiddleCenter;
                b.Location = new Point(kenar + (i % sutun) * (w + araliq), kenar + (i / sutun) * (h + araliq));
                b.Size = new Size(w, h);

                if (q == null)
                {
                    bos++;
                    b.BackColor = Theme.SoftTeal;
                    b.ForeColor = Theme.PrimaryDark;
                    b.Text = Dil.T("OTAQ") + " " + o.Nomre
                        + "\r\n\r\n" + Dil.OtaqTipi(o.Tip) + " · " + o.Qiymet.ToString("0") + " " + Dil.T("AZN/gecə")
                        + "\r\n" + Dil.T("Qonaq sayı:") + " 0 / " + o.Tutum
                        + "\r\n\r\n● " + Dil.T("BOŞ");

                    string nomre = o.Nomre;
                    b.Click += (s, ev) =>
                    {
                        using (var f = new QeydiyyatForm(nomre))
                        {
                            f.ShowDialog(this);
                        }
                        OdalariQur();
                    };
                }
                else
                {
                    dolu++;
                    if (buGunCixir)
                    {
                        b.BackColor = Theme.SoftAmber;
                        b.ForeColor = Theme.Warning;
                    }
                    else
                    {
                        b.BackColor = Theme.SoftRed;
                        b.ForeColor = Theme.Danger;
                    }

                    b.Text = Dil.T("OTAQ") + " " + o.Nomre
                        + "\r\n\r\n" + Dil.OtaqTipi(o.Tip) + " · " + o.Qiymet.ToString("0") + " " + Dil.T("AZN/gecə")
                        + "\r\n" + Dil.T("Qonaq:") + " " + q.TamAd
                        + "\r\n" + Dil.T("Qonaq sayı:") + " " + q.QonaqSayi + " / " + o.Tutum
                        + "\r\n" + q.Giris.ToString("dd.MM") + " – " + q.Cixis.ToString("dd.MM")
                        + "\r\n\r\n● " + (buGunCixir ? Dil.T("BU GÜN ÇIXIŞ") : Dil.T("DOLU"));

                    Qonaq qonaq = q;
                    string nomre = o.Nomre;
                    string tip = o.Tip;
                    int tutum = o.Tutum;
                    b.Click += (s, ev) =>
                    {
                        MessageBox.Show(
                            Dil.T("Otaq") + " " + nomre + " " + Dil.T("hazırda doludur.") + "\n\n"
                            + Dil.T("Qonaq:") + " " + qonaq.TamAd + "\n"
                            + Dil.T("Telefon:") + " " + qonaq.Telefon + "\n"
                            + Dil.T("Tip:") + " " + Dil.OtaqTipi(tip) + "\n"
                            + Dil.T("Qonaq sayı:") + " " + qonaq.QonaqSayi + " / " + tutum + "\n"
                            + Dil.T("Giriş:") + " " + qonaq.Giris.ToString("dd.MM.yyyy") + "\n"
                            + Dil.T("Çıxış:") + " " + qonaq.Cixis.ToString("dd.MM.yyyy") + "\n"
                            + Dil.T("Məbləğ:") + " " + qonaq.Mebleg.ToString("0.00") + " AZN\n"
                            + Dil.T("Ödənilib:") + " " + qonaq.Odenilmis.ToString("0.00") + " AZN\n"
                            + Dil.T("Qalan borc:") + " " + qonaq.QaliqBorcu.ToString("0.00") + " AZN\n"
                            + Dil.T("Status:") + " " + Dil.Status(qonaq.Status),
                            Dil.T("Otaq") + " " + nomre,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    };
                }

                pnlRooms.Controls.Add(b);
            }

            lblStats.Text = Dil.T("Ümumi:") + " " + Veriler.Otaqlar.Count + " " + Dil.T("otaq sayı")
                + "   |   " + Dil.T("Boş:") + " " + bos
                + "   |   " + Dil.T("Dolu:") + " " + dolu;
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            OdalariQur();
        }

        private void btnQeydiyyat_Click(object sender, EventArgs e)
        {
            using (var f = new QeydiyyatForm())
            {
                f.ShowDialog(this);
            }
            OdalariQur();
        }
    }
}
