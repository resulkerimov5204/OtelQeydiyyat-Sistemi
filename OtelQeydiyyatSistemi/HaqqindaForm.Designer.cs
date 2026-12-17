namespace OtelQeydiyyatSistemi
{
    partial class HaqqindaForm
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
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBasliq = new System.Windows.Forms.Label();
            this.lblAltBasliq = new System.Windows.Forms.Label();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.rtbInfo = new System.Windows.Forms.RichTextBox();
            this.lblZoom = new System.Windows.Forms.Label();
            this.trkZoom = new System.Windows.Forms.TrackBar();
            this.lblZoomDeyer = new System.Windows.Forms.Label();
            this.btnReng = new System.Windows.Forms.Button();
            this.btnSrift = new System.Windows.Forms.Button();
            this.btnBagla = new System.Windows.Forms.Button();
            this.lblMuellif = new System.Windows.Forms.Label();

            // ---------- BAŞLIQ ----------
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(24, 14);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(56, 56);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBasliq.Location = new System.Drawing.Point(92, 14);
            this.lblBasliq.Name = "lblBasliq";
            this.lblBasliq.Text = "Layihə Haqqında";

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAltBasliq.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAltBasliq.Location = new System.Drawing.Point(94, 46);
            this.lblAltBasliq.Name = "lblAltBasliq";
            this.lblAltBasliq.Text = "Otel İdarəetmə Sistemi — C# Windows Forms kurs layihəsi";

            // ---------- PANEL ----------
            this.pnlInfo.BackColor = System.Drawing.Color.White;
            this.pnlInfo.Location = new System.Drawing.Point(24, 86);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(756, 460);

            this.rtbInfo.BackColor = System.Drawing.Color.White;
            this.rtbInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbInfo.Location = new System.Drawing.Point(20, 18);
            this.rtbInfo.Name = "rtbInfo";
            this.rtbInfo.ReadOnly = true;
            this.rtbInfo.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbInfo.Size = new System.Drawing.Size(716, 296);
            this.rtbInfo.TabIndex = 0;
            this.rtbInfo.Text = "";

            this.lblZoom.AutoSize = true;
            this.lblZoom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblZoom.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblZoom.Location = new System.Drawing.Point(20, 334);
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.Text = "Mətn ölçüsü:";

            this.trkZoom.AutoSize = false;
            this.trkZoom.LargeChange = 2;
            this.trkZoom.Location = new System.Drawing.Point(122, 320);
            this.trkZoom.Maximum = 20;
            this.trkZoom.Minimum = 8;
            this.trkZoom.Name = "trkZoom";
            this.trkZoom.Size = new System.Drawing.Size(290, 45);
            this.trkZoom.SmallChange = 1;
            this.trkZoom.TabIndex = 1;
            this.trkZoom.TickFrequency = 2;
            this.trkZoom.Value = 10;
            this.trkZoom.Scroll += new System.EventHandler(this.trkZoom_Scroll);

            this.lblZoomDeyer.AutoSize = true;
            this.lblZoomDeyer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblZoomDeyer.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblZoomDeyer.Location = new System.Drawing.Point(420, 334);
            this.lblZoomDeyer.Name = "lblZoomDeyer";
            this.lblZoomDeyer.Text = "100%";

            this.btnReng.Location = new System.Drawing.Point(20, 382);
            this.btnReng.Name = "btnReng";
            this.btnReng.Size = new System.Drawing.Size(150, 38);
            this.btnReng.TabIndex = 2;
            this.btnReng.Text = "Mətn rəngi";
            this.btnReng.Click += new System.EventHandler(this.btnReng_Click);

            this.btnSrift.Location = new System.Drawing.Point(182, 382);
            this.btnSrift.Name = "btnSrift";
            this.btnSrift.Size = new System.Drawing.Size(150, 38);
            this.btnSrift.TabIndex = 3;
            this.btnSrift.Text = "Şrift seç";
            this.btnSrift.Click += new System.EventHandler(this.btnSrift_Click);

            this.btnBagla.Location = new System.Drawing.Point(344, 382);
            this.btnBagla.Name = "btnBagla";
            this.btnBagla.Size = new System.Drawing.Size(150, 38);
            this.btnBagla.TabIndex = 4;
            this.btnBagla.Text = "Bağla";
            this.btnBagla.Click += new System.EventHandler(this.btnBagla_Click);

            this.lblMuellif.AutoSize = true;
            this.lblMuellif.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMuellif.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblMuellif.Location = new System.Drawing.Point(20, 432);
            this.lblMuellif.Name = "lblMuellif";
            this.lblMuellif.Text = "Hazırladı: Resul Kerimov   |   Əlaqə: 070-827-79-16   |   rkerimov16@std.beu.edu.az";

            this.pnlInfo.Controls.Add(this.rtbInfo);
            this.pnlInfo.Controls.Add(this.lblZoom);
            this.pnlInfo.Controls.Add(this.trkZoom);
            this.pnlInfo.Controls.Add(this.lblZoomDeyer);
            this.pnlInfo.Controls.Add(this.btnReng);
            this.pnlInfo.Controls.Add(this.btnSrift);
            this.pnlInfo.Controls.Add(this.btnBagla);
            this.pnlInfo.Controls.Add(this.lblMuellif);

            // ---------- FORM ----------
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(804, 570);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.lblBasliq);
            this.Controls.Add(this.lblAltBasliq);
            this.Controls.Add(this.pnlInfo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HaqqindaForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Haqqında — Otel Sistemi";
            this.Load += new System.EventHandler(this.HaqqindaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.trkZoom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkZoom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBasliq, lblAltBasliq, lblZoom, lblZoomDeyer, lblMuellif;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.RichTextBox rtbInfo;
        private System.Windows.Forms.TrackBar trkZoom;
        private System.Windows.Forms.Button btnReng, btnSrift, btnBagla;
    }
}
