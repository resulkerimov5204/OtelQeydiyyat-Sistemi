using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>Seçilmiş qonaq üçün ödəniş məlumatlarının redaktəsi.</summary>
    public partial class OdenisForm : Form
    {
        private readonly Qonaq qonaq;

        public OdenisForm(Qonaq q)
        {
            InitializeComponent();
            qonaq = q;
        }

        private void OdenisForm_Load(object sender, EventArgs e)
        {
            Theme.Dugme(btnYaddaSaxla, Theme.Primary);
            Theme.Dugme(btnLegv, Color.FromArgb(100, 116, 139));

            Ayarlar.FormuTetbiq(this);

            lblQonaq.Text = Dil.T("Qonaq:") + " " + qonaq.TamAd;
            lblOtaq.Text = Dil.T("Otaq:") + " " + qonaq.OtaqNo + " · " + Dil.OtaqTipi(qonaq.OtaqTipi);
            lblMebleg.Text = Dil.T("Ümumi məbləğ:") + " " + qonaq.Mebleg.ToString("0.00") + " AZN";

            cmbOdenis.Items.Clear();
            cmbOdenis.Items.Add(Dil.T("Nağd"));
            cmbOdenis.Items.Add(Dil.T("Kart"));
            cmbOdenis.SelectedIndex = qonaq.OdenisUsulu == "Kart" ? 1 : 0;

            numOdenilmis.Maximum = Math.Max(0m, qonaq.Mebleg);
            numOdenilmis.Value = Math.Max(numOdenilmis.Minimum, Math.Min(numOdenilmis.Maximum, qonaq.Odenilmis));
            QaliqYenile();
        }

        private void QaliqYenile()
        {
            decimal qaliq = Math.Max(0m, qonaq.Mebleg - numOdenilmis.Value);
            lblQaliq.Text = Dil.T("Qalan borc:") + " " + qaliq.ToString("0.00") + " AZN";
            lblQaliq.ForeColor = qaliq > 0 ? Theme.Danger : Theme.Success;
        }

        private void numOdenilmis_ValueChanged(object sender, EventArgs e)
        {
            if (lblQaliq != null) QaliqYenile();
        }

        private void btnYaddaSaxla_Click(object sender, EventArgs e)
        {
            if (numOdenilmis.Value > qonaq.Mebleg)
            {
                MessageBox.Show(
                    Dil.T("Ödənilmiş məbləğ ümumi məbləğdən çox ola bilməz."),
                    Dil.T("Xəbərdarlıq"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            qonaq.OdenisUsulu = cmbOdenis.SelectedIndex == 1 ? "Kart" : "Nağd";
            qonaq.Odenilmis = numOdenilmis.Value;
            Veriler.Saxla();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnLegv_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
