namespace OtelQeydiyyatSistemi
{
    partial class AyarlarForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblBasliq = new System.Windows.Forms.Label();
            this.lblAlt = new System.Windows.Forms.Label();
            this.pnl = new System.Windows.Forms.Panel();
            this.lblDil = new System.Windows.Forms.Label();
            this.cmbDil = new System.Windows.Forms.ComboBox();
            this.lblSrift = new System.Windows.Forms.Label();
            this.lblCariFont = new System.Windows.Forms.Label();
            this.btnSriftSec = new System.Windows.Forms.Button();
            this.btnIlkin = new System.Windows.Forms.Button();
            this.btnYaddaSaxla = new System.Windows.Forms.Button();
            this.btnLegv = new System.Windows.Forms.Button();

            this.pnl.SuspendLayout();
            this.SuspendLayout();

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblBasliq.Location = new System.Drawing.Point(28, 20);
            this.lblBasliq.Text = "Dil və şrift parametrləri";

            this.lblAlt.AutoSize = true;
            this.lblAlt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAlt.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAlt.Location = new System.Drawing.Point(30, 56);
            this.lblAlt.Text = "Seçilmiş dil və şrift bütün pəncərələrə tətbiq olunur.";

            this.pnl.BackColor = System.Drawing.Color.White;
            this.pnl.Location = new System.Drawing.Point(28, 90);
            this.pnl.Size = new System.Drawing.Size(464, 190);

            this.lblDil.AutoSize = true;
            this.lblDil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDil.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDil.Location = new System.Drawing.Point(20, 18);
            this.lblDil.Text = "Dil";

            this.cmbDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDil.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDil.Location = new System.Drawing.Point(20, 44);
            this.cmbDil.Size = new System.Drawing.Size(424, 28);

            this.lblSrift.AutoSize = true;
            this.lblSrift.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSrift.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSrift.Location = new System.Drawing.Point(20, 86);
            this.lblSrift.Text = "Şrift";

            this.lblCariFont.AutoSize = true;
            this.lblCariFont.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCariFont.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCariFont.Location = new System.Drawing.Point(20, 110);
            this.lblCariFont.Text = "Cari şrift: Segoe UI";

            this.btnSriftSec.Location = new System.Drawing.Point(20, 138);
            this.btnSriftSec.Size = new System.Drawing.Size(150, 34);
            this.btnSriftSec.Text = "Şrift seç";
            this.btnSriftSec.Click += new System.EventHandler(this.btnSriftSec_Click);

            this.btnIlkin.Location = new System.Drawing.Point(184, 138);
            this.btnIlkin.Size = new System.Drawing.Size(160, 34);
            this.btnIlkin.Text = "İlkin şrift";
            this.btnIlkin.Click += new System.EventHandler(this.btnIlkin_Click);

            this.pnl.Controls.Add(this.lblDil);
            this.pnl.Controls.Add(this.cmbDil);
            this.pnl.Controls.Add(this.lblSrift);
            this.pnl.Controls.Add(this.lblCariFont);
            this.pnl.Controls.Add(this.btnSriftSec);
            this.pnl.Controls.Add(this.btnIlkin);

            this.btnYaddaSaxla.Location = new System.Drawing.Point(232, 300);
            this.btnYaddaSaxla.Size = new System.Drawing.Size(140, 40);
            this.btnYaddaSaxla.Text = "Yadda saxla";
            this.btnYaddaSaxla.Click += new System.EventHandler(this.btnYaddaSaxla_Click);

            this.btnLegv.Location = new System.Drawing.Point(384, 300);
            this.btnLegv.Size = new System.Drawing.Size(108, 40);
            this.btnLegv.Text = "Ləğv et";
            this.btnLegv.Click += new System.EventHandler(this.btnLegv_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(520, 362);
            this.Controls.Add(this.lblBasliq);
            this.Controls.Add(this.lblAlt);
            this.Controls.Add(this.pnl);
            this.Controls.Add(this.btnYaddaSaxla);
            this.Controls.Add(this.btnLegv);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AyarlarForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Dil və şrift parametrləri";
            this.Load += new System.EventHandler(this.AyarlarForm_Load);

            this.pnl.ResumeLayout(false);
            this.pnl.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBasliq, lblAlt;
        private System.Windows.Forms.Panel pnl;
        private System.Windows.Forms.Label lblDil, lblSrift, lblCariFont;
        private System.Windows.Forms.ComboBox cmbDil;
        private System.Windows.Forms.Button btnSriftSec, btnIlkin, btnYaddaSaxla, btnLegv;
    }
}
