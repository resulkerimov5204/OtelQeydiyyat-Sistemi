using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>
    /// Qonaqlar formu: bütün qeydiyyatların siyahısı, axtarış, status filtri,
    /// ödəniş, qəbz, checkout (çıxış) və silmə əməliyyatları.
    /// </summary>
    public partial class QonaqlarForm : Form
    {
        private bool yuklenir = false;

        public QonaqlarForm()
        {
            InitializeComponent();
        }

        private void QonaqlarForm_Load(object sender, EventArgs e)
        {
            Theme.GridStill(dgvQonaqlar);
            Theme.Dugme(btnCheckout, Theme.Success);
            Theme.Dugme(btnOdenis, Theme.Primary);
            Theme.Dugme(btnQebz, Theme.Info);
            Theme.Dugme(btnSil, Theme.Danger);
            Theme.Dugme(btnYenile, Color.FromArgb(100, 116, 139));
            Theme.Dugme(btnBagla, Color.FromArgb(100, 116, 139));

            Ayarlar.FormuTetbiq(this);

            yuklenir = true;
            cmbStatus.Items.Clear();
            foreach (string s in Dil.StatusSiyahisi()) cmbStatus.Items.Add(s);
            cmbStatus.SelectedIndex = 0;
            yuklenir = false;

            GridDoldur();
        }

        private void GridDoldur(int? secilecekId = null)
        {
            yuklenir = true;
            dgvQonaqlar.Rows.Clear();

            string axtar = txtAxtar.Text;
            string status = Dil.StatusSecimden(cmbStatus.SelectedIndex);
            int say = 0;

            foreach (Qonaq q in Veriler.Qonaqlar)
            {
                if (status != "Hamısı" && q.Status != status) continue;

                string menbe = string.Join(" ", new string[]
                {
                    q.Ad, q.Soyad, q.Telefon, q.FinNomresi, q.OtaqNo, q.OtaqTipi, q.Email, q.Status,
                    Dil.Status(q.Status), Dil.OdenisUsulu(q.OdenisUsulu)
                });
                if (!IcindeVar(menbe, axtar)) continue;

                int indeks = dgvQonaqlar.Rows.Add(
                    q.Id,
                    q.TamAd,
                    q.FinNomresi,
                    q.Telefon,
                    q.OtaqNo,
                    q.Giris.ToString("dd.MM.yyyy"),
                    q.Cixis.ToString("dd.MM.yyyy"),
                    q.Gece,
                    q.Mebleg.ToString("0.00"),
                    Dil.OdenisUsulu(q.OdenisUsulu),
                    q.Odenilmis.ToString("0.00"),
                    q.QaliqBorcu.ToString("0.00"),
                    Dil.Status(q.Status));

                DataGridViewCell statusHucre = dgvQonaqlar.Rows[indeks].Cells["colStatus"];
                statusHucre.Style.ForeColor = Theme.StatusRengi(q.Status);
                statusHucre.Style.Font = Ayarlar.CariFont(9F, FontStyle.Bold);

                DataGridViewCell qaliqHucre = dgvQonaqlar.Rows[indeks].Cells["colQaliq"];
                qaliqHucre.Style.ForeColor = q.QaliqBorcu > 0 ? Theme.Danger : Theme.Success;
                qaliqHucre.Style.Font = Ayarlar.CariFont(9F, FontStyle.Bold);

                say++;
            }

            dgvQonaqlar.ClearSelection();
            lblSay.Text = (string.IsNullOrWhiteSpace(axtar) && status == "Hamısı"
                ? Dil.T("Ümumi:")
                : Dil.T("Tapıldı:")) + " " + say + " " + Dil.T("qonaq");

            DateTime buGun = DateTime.Today;
            lblXulase.Text = Dil.T("Aktiv:") + " " + Veriler.Qonaqlar.Count(q => q.Status == "Aktiv")
                + "   |   " + Dil.T("Bu gün çıxış:") + " " + Veriler.Qonaqlar.Count(q => q.Cixis.Date == buGun && q.Status != "Çıxış etdi")
                + "   |   " + Dil.T("Ümumi gəlir:") + " " + Veriler.Qonaqlar.Sum(q => q.Mebleg).ToString("0.00") + " AZN";

            yuklenir = false;

            if (secilecekId.HasValue) SetiriSec(secilecekId.Value);
            SecimiYenile();
        }

        private static bool IcindeVar(string menbe, string axtar)
        {
            if (string.IsNullOrWhiteSpace(axtar)) return true;
            CompareInfo ci = CultureInfo.GetCultureInfo("az-Latn-AZ").CompareInfo;
            return ci.IndexOf(menbe ?? "", axtar, CompareOptions.IgnoreCase) >= 0;
        }

        private void SetiriSec(int id)
        {
            foreach (DataGridViewRow row in dgvQonaqlar.Rows)
            {
                if (Convert.ToInt32(row.Cells["colId"].Value) == id)
                {
                    row.Selected = true;
                    break;
                }
            }
        }

        private Qonaq SeciliQonaq()
        {
            if (dgvQonaqlar.SelectedRows.Count == 0) return null;
            DataGridViewRow row = dgvQonaqlar.SelectedRows[0];
            if (row.Cells["colId"].Value == null) return null;
            return Veriler.QonaqTap(Convert.ToInt32(row.Cells["colId"].Value));
        }

        private void SecimiYenile()
        {
            Qonaq q = SeciliQonaq();
            if (q == null)
            {
                lblSecim.Text = Dil.T("Seçilmiş qonaq: yoxdur");
                return;
            }
            lblSecim.Text = Dil.T("Seçilmiş qonaq:") + " #" + q.Id + "  " + q.TamAd
                + "  |  " + Dil.T("Otaq") + " " + q.OtaqNo + " (" + Dil.OtaqTipi(q.OtaqTipi) + ")"
                + "  |  " + q.Giris.ToString("dd.MM.yyyy") + " – " + q.Cixis.ToString("dd.MM.yyyy")
                + "  |  " + Dil.T("Qalan borc:") + " " + q.QaliqBorcu.ToString("0.00") + " AZN"
                + "  |  " + Dil.T("Status:") + " " + Dil.Status(q.Status);
        }

        private void Mesaj(string metn, bool xeta)
        {
            lblMesaj.ForeColor = xeta ? Theme.Danger : Theme.Success;
            lblMesaj.Text = metn;
        }

        private void txtAxtar_TextChanged(object sender, EventArgs e)
        {
            if (yuklenir) return;
            Mesaj("", false);
            GridDoldur();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yuklenir) return;
            Mesaj("", false);
            GridDoldur();
        }

        private void dgvQonaqlar_SelectionChanged(object sender, EventArgs e)
        {
            if (yuklenir) return;
            SecimiYenile();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            Qonaq q = SeciliQonaq();
            if (q == null)
            {
                Mesaj(Dil.T("Checkout üçün əvvəlcə cədvəldən qonaq seçin."), true);
                return;
            }
            if (q.Status == "Çıxış etdi")
            {
                Mesaj(Dil.T("Bu qonaq artıq çıxış edib."), true);
                return;
            }

            DialogResult cavab = MessageBox.Show(
                string.Format(Dil.T("{0} (otaq {1}) çıxış etsin?\nOtaq boş sayılacaq."), q.TamAd, q.OtaqNo),
                Dil.T("Checkout təsdiqi"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cavab != DialogResult.Yes) return;

            q.Status = "Çıxış etdi";
            Veriler.Saxla();
            GridDoldur(q.Id);
            Mesaj(string.Format(Dil.T("{0} çıxış etdi. Otaq {1} boşdur."), q.TamAd, q.OtaqNo), false);
        }

        private void btnOdenis_Click(object sender, EventArgs e)
        {
            Qonaq q = SeciliQonaq();
            if (q == null)
            {
                Mesaj(Dil.T("Ödəniş üçün əvvəlcə cədvəldən qonaq seçin."), true);
                return;
            }

            using (var f = new OdenisForm(q))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    GridDoldur(q.Id);
                    Mesaj(Dil.T("Ödəniş məlumatları yeniləndi."), false);
                }
            }
        }

        private void btnQebz_Click(object sender, EventArgs e)
        {
            Qonaq q = SeciliQonaq();
            if (q == null)
            {
                Mesaj(Dil.T("Qəbz yaratmaq üçün əvvəlcə cədvəldən qonaq seçin."), true);
                return;
            }

            using (var f = new QebzForm(q))
            {
                f.ShowDialog(this);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            Qonaq q = SeciliQonaq();
            if (q == null)
            {
                Mesaj(Dil.T("Silmək üçün əvvəlcə cədvəldən qonaq seçin."), true);
                return;
            }

            DialogResult cavab = MessageBox.Show(
                string.Format(Dil.T("{0} adlı qonağın qeydiyyatını silmək istədiyinizə əminsiniz?"), q.TamAd),
                Dil.T("Silmə təsdiqi"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cavab != DialogResult.Yes) return;

            Veriler.Qonaqlar.Remove(q);
            Veriler.Saxla();
            GridDoldur();
            Mesaj(Dil.T("Qonaq qeydiyyatı silindi."), false);
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            Veriler.Yukle();
            GridDoldur();
            Mesaj(Dil.T("Məlumatlar yenidən yükləndi."), false);
        }

        private void btnBagla_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
