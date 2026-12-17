namespace OtelQeydiyyatSistemi
{
    partial class OtaqlarForm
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
            this.lblAltBasliq = new System.Windows.Forms.Label();
            this.pnlRooms = new System.Windows.Forms.Panel();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblLegend = new System.Windows.Forms.Label();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnQeydiyyat = new System.Windows.Forms.Button();

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBasliq.Location = new System.Drawing.Point(24, 14);
            this.lblBasliq.Text = "Otaqların Vəziyyəti";

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAltBasliq.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAltBasliq.Location = new System.Drawing.Point(26, 46);
            this.lblAltBasliq.Text = "Bu gün otaqlarda qalan qonaqlar. Boş otağa klikləyərək qeydiyyat aça bilərsiniz.";

            this.pnlRooms.BackColor = System.Drawing.Color.White;
            this.pnlRooms.Location = new System.Drawing.Point(24, 80);
            this.pnlRooms.Size = new System.Drawing.Size(1132, 560);

            this.lblStats.AutoSize = true;
            this.lblStats.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStats.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStats.Location = new System.Drawing.Point(24, 656);
            this.lblStats.Text = "Ümumi: 0 otaq   |   Boş: 0   |   Dolu: 0";

            this.lblLegend.AutoSize = true;
            this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLegend.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLegend.Location = new System.Drawing.Point(24, 688);
            this.lblLegend.Text = "Yaşıl — boş otaq, qırmızı — dolu otaq, sarı — bu gün çıxış edəcək qonaq.";

            this.btnYenile.Location = new System.Drawing.Point(892, 652);
            this.btnYenile.Size = new System.Drawing.Size(126, 40);
            this.btnYenile.Text = "Yenilə";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.btnQeydiyyat.Location = new System.Drawing.Point(1030, 652);
            this.btnQeydiyyat.Size = new System.Drawing.Size(126, 40);
            this.btnQeydiyyat.Text = "Yeni qeydiyyat";
            this.btnQeydiyyat.Click += new System.EventHandler(this.btnQeydiyyat_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1180, 730);
            this.Controls.Add(this.lblBasliq);
            this.Controls.Add(this.lblAltBasliq);
            this.Controls.Add(this.pnlRooms);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.lblLegend);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.btnQeydiyyat);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OtaqlarForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Otaqlar — Otel Sistemi";
            this.Load += new System.EventHandler(this.OtaqlarForm_Load);
            this.SuspendLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBasliq, lblAltBasliq;
        private System.Windows.Forms.Panel pnlRooms;
        private System.Windows.Forms.Label lblStats, lblLegend;
        private System.Windows.Forms.Button btnYenile, btnQeydiyyat;
    }
}
