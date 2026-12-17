using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>
    /// Əsas pəncərə — idarəetmə paneli (dashboard).
    /// </summary>
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Theme.GridStill(dgvSonQeydiyyatlar);

            // Şəkillər Images qovluğundan yüklənir
            picLogo.Image = Theme.Sekil("logo.png");
            picBanner.Image = Theme.Sekil("banner.png");
            btnNavDashboard.Image = Theme.Sekil("menu_dashboard.png", 22);
            btnNavQeydiyyat.Image = Theme.Sekil("menu_appointments.png", 22);
            btnNavQonaqlar.Image = Theme.Sekil("menu_patients.png", 22);
            btnNavOtaqlar.Image = Theme.Sekil("menu_rooms.png", 22);
            btnNavHesabatlar.Image = Theme.Sekil("menu_reports.png", 22);
            btnNavHaqqinda.Image = Theme.Sekil("menu_about.png", 22);
            btnLogout.Image = Theme.Sekil("menu_logout.png", 22);
            picCard1.Image = Theme.Sekil("menu_patients.png", 22);
            picCard2.Image = Theme.Sekil("menu_rooms.png", 22);
            picCard3.Image = Theme.Sekil("menu_rooms.png", 22);
            picCard4.Image = Theme.Sekil("menu_appointments.png", 22);

            Ayarlar.FormuTetbiq(this);
            SaatiYenile();
            timerClock.Start();
            PaneliYenile();
        }

        // ---------- Saat və tarix (Timer hər saniyə çağırır) ----------
        private void timerClock_Tick(object sender, EventArgs e)
        {
            SaatiYenile();
        }

        private void SaatiYenile()
        {
            DateTime indi = DateTime.Now;
            string[] gunler = { "bazar", "bazar ertəsi", "çərşənbə axşamı", "çərşənbə", "cümə axşamı", "cümə", "şənbə" };

            lblSaat.Text = indi.ToString("HH:mm:ss");
            lblTarix.Text = indi.ToString("dd.MM.yyyy") + ", " + Dil.T(gunler[(int)indi.DayOfWeek]);
            lblStatusDate.Text = indi.ToString("dd.MM.yyyy");
        }

        // ---------- Statistika və cədvəli yeniləmə ----------
        public void PaneliYenile()
        {
            DateTime buGun = DateTime.Today;

            int dolu = 0;
            foreach (var o in Veriler.Otaqlar)
                if (Veriler.OtaqdaQalan(o.Nomre) != null) dolu++;

            lblStatQonaq.Text = Veriler.Qonaqlar.Count.ToString();
            lblStatBos.Text = (Veriler.Otaqlar.Count - dolu).ToString();
            lblStatDolu.Text = dolu.ToString();
            lblStatBugun.Text = Veriler.Qonaqlar.Count(q => q.Giris.Date == buGun).ToString();

            dgvSonQeydiyyatlar.Rows.Clear();

            var son = Veriler.Qonaqlar
                .OrderByDescending(q => q.Giris)
                .ThenByDescending(q => q.Id)
                .Take(8);

            foreach (var q in son)
            {
                int indeks = dgvSonQeydiyyatlar.Rows.Add(
                    q.TamAd,
                    q.OtaqNo,
                    q.Giris.ToString("dd.MM.yyyy"),
                    q.Cixis.ToString("dd.MM.yyyy"),
                    q.Gece,
                    q.Mebleg.ToString("0.00") + " AZN",
                    Dil.Status(q.Status));

                DataGridViewCell statusHucre = dgvSonQeydiyyatlar.Rows[indeks].Cells["colStatus"];
                statusHucre.Style.ForeColor = Theme.StatusRengi(q.Status);
                statusHucre.Style.Font = Ayarlar.CariFont(9F, FontStyle.Bold);
            }
            dgvSonQeydiyyatlar.ClearSelection();

            lblStatusSpring.Text = Dil.T("Son yenilənmə:") + " " + DateTime.Now.ToString("HH:mm:ss");
        }

        // ---------- Formaların açılması (ShowDialog) ----------
        private void QeydiyyatAc(object sender, EventArgs e)
        {
            using (var f = new QeydiyyatForm())
            {
                f.ShowDialog(this);
            }
            PaneliYenile();
        }

        private void QonaqlariAc(object sender, EventArgs e)
        {
            using (var f = new QonaqlarForm())
            {
                f.ShowDialog(this);
            }
            PaneliYenile();
        }

        private void OtaqlariAc(object sender, EventArgs e)
        {
            using (var f = new OtaqlarForm())
            {
                f.ShowDialog(this);
            }
            PaneliYenile();
        }

        private void HesabatlarAc(object sender, EventArgs e)
        {
            using (var f = new HesabatlarForm())
            {
                f.ShowDialog(this);
            }
            PaneliYenile();
        }

        private void HaqqindaAc(object sender, EventArgs e)
        {
            using (var f = new HaqqindaForm())
            {
                f.ShowDialog(this);
            }
        }

        private void MenuYenile_Click(object sender, EventArgs e)
        {
            Veriler.Yukle();
            PaneliYenile();
            MessageBox.Show(Dil.T("Məlumatlar yenidən yükləndi."), Dil.T("Məlumat"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AyarlarAc(object sender, EventArgs e)
        {
            using (var f = new AyarlarForm())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    Ayarlar.FormuTetbiq(this);
                    SaatiYenile();
                    PaneliYenile();
                }
            }
        }

        private void CixisEt(object sender, EventArgs e)
        {
            DialogResult cavab = MessageBox.Show(
                Dil.T("Sistemdən çıxmaq istədiyinizə əminsiniz?"),
                Dil.T("Çıxış"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cavab == DialogResult.Yes)
            {
                timerClock.Stop();
                Veriler.Saxla();
                this.Close();
            }
        }
    }
}
