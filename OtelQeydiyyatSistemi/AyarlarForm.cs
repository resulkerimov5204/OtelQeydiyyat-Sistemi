using System;
using System.Drawing;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>Dil (az/en/ru) və şrift seçimi pəncərəsi.</summary>
    public partial class AyarlarForm : Form
    {
        private string seciliFont = "Segoe UI";

        public AyarlarForm()
        {
            InitializeComponent();
        }

        private void AyarlarForm_Load(object sender, EventArgs e)
        {
            Theme.Dugme(btnYaddaSaxla, Theme.Primary);
            Theme.Dugme(btnLegv, Color.FromArgb(100, 116, 139));
            Theme.Dugme(btnSriftSec, Theme.Info);
            Theme.Dugme(btnIlkin, Color.FromArgb(100, 116, 139));

            cmbDil.Items.Clear();
            cmbDil.Items.Add("Azərbaycan");
            cmbDil.Items.Add("English");
            cmbDil.Items.Add("Русский");
            cmbDil.SelectedIndex = Ayarlar.DilKodu == "en" ? 1 : (Ayarlar.DilKodu == "ru" ? 2 : 0);

            seciliFont = Ayarlar.FontAdi;
            Ayarlar.FormuTetbiq(this);
            FontGoster();
        }

        private void FontGoster()
        {
            lblCariFont.Text = Dil.T("Cari şrift:") + " " + seciliFont;
        }

        private void btnSriftSec_Click(object sender, EventArgs e)
        {
            using (var fd = new FontDialog())
            {
                fd.ShowEffects = false;
                fd.ShowColor = false;
                try
                {
                    fd.Font = new Font(seciliFont, 10F);
                }
                catch
                {
                    fd.Font = new Font("Segoe UI", 10F);
                }

                if (fd.ShowDialog(this) == DialogResult.OK)
                {
                    seciliFont = fd.Font.Name;
                    FontGoster();
                }
            }
        }

        private void btnIlkin_Click(object sender, EventArgs e)
        {
            seciliFont = "Segoe UI";
            FontGoster();
        }

        private void btnYaddaSaxla_Click(object sender, EventArgs e)
        {
            Ayarlar.DilKodu = cmbDil.SelectedIndex == 1 ? "en" : (cmbDil.SelectedIndex == 2 ? "ru" : "az");
            Ayarlar.FontAdi = string.IsNullOrWhiteSpace(seciliFont) ? "Segoe UI" : seciliFont;
            Dil.Cari = Ayarlar.DilKodu;
            Ayarlar.Saxla();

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
