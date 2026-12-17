using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            picSide.Image = Theme.Sekil("login_side.png");
            Theme.Dugme(btnLogin, Theme.Primary);
            Ayarlar.FormuTetbiq(this);
            txtUser.Focus();
        }

        private void chkGoster_CheckedChanged(object sender, EventArgs e)
        {
            // CheckBox işarələnəndə şifrə açıq mətn kimi görünür
            txtPass.UseSystemPasswordChar = !chkGoster.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            lblXeta.Visible = false;

            string istifadeci = txtUser.Text.Trim();
            string sifre = txtPass.Text;
            bool dogrudur = true;

            if (istifadeci.Length == 0)
            {
                errorProvider1.SetError(txtUser, Dil.T("İstifadəçi adı boş ola bilməz."));
                dogrudur = false;
            }
            if (sifre.Length == 0)
            {
                errorProvider1.SetError(txtPass, Dil.T("Şifrə boş ola bilməz."));
                dogrudur = false;
            }
            if (!dogrudur)
            {
                SystemSounds.Hand.Play();
                return;
            }

            if (!Veriler.GirisYoxla(istifadeci, sifre))
            {
                lblXeta.Text = Dil.T("İstifadəçi adı və ya şifrə yanlışdır!");
                lblXeta.Visible = true;
                errorProvider1.SetError(txtPass, Dil.T("Yanlış şifrə."));
                SystemSounds.Hand.Play();
                txtPass.SelectAll();
                txtPass.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
