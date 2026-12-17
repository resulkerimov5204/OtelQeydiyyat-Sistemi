namespace OtelQeydiyyatSistemi
{
    partial class OdenisForm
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
            this.pnl = new System.Windows.Forms.Panel();
            this.lblQonaq = new System.Windows.Forms.Label();
            this.lblOtaq = new System.Windows.Forms.Label();
            this.lblMebleg = new System.Windows.Forms.Label();
            this.lblOdenis = new System.Windows.Forms.Label();
            this.cmbOdenis = new System.Windows.Forms.ComboBox();
            this.lblOdenilmis = new System.Windows.Forms.Label();
            this.numOdenilmis = new System.Windows.Forms.NumericUpDown();
            this.lblQaliq = new System.Windows.Forms.Label();
            this.btnYaddaSaxla = new System.Windows.Forms.Button();
            this.btnLegv = new System.Windows.Forms.Button();

            this.pnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOdenilmis)).BeginInit();
            this.SuspendLayout();

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblBasliq.Location = new System.Drawing.Point(24, 18);
            this.lblBasliq.Text = "Ödəniş əməliyyatı";

            this.pnl.BackColor = System.Drawing.Color.White;
            this.pnl.Location = new System.Drawing.Point(24, 64);
            this.pnl.Size = new System.Drawing.Size(412, 272);

            this.lblQonaq.AutoSize = true;
            this.lblQonaq.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQonaq.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblQonaq.Location = new System.Drawing.Point(20, 16);
            this.lblQonaq.Text = "Qonaq:";

            this.lblOtaq.AutoSize = true;
            this.lblOtaq.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOtaq.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblOtaq.Location = new System.Drawing.Point(20, 42);
            this.lblOtaq.Text = "Otaq:";

            this.lblMebleg.AutoSize = true;
            this.lblMebleg.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMebleg.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblMebleg.Location = new System.Drawing.Point(20, 70);
            this.lblMebleg.Text = "Ümumi məbləğ: 0.00 AZN";

            this.lblOdenis.AutoSize = true;
            this.lblOdenis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOdenis.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOdenis.Location = new System.Drawing.Point(20, 108);
            this.lblOdenis.Text = "Ödəniş üsulu";

            this.cmbOdenis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdenis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOdenis.Location = new System.Drawing.Point(20, 130);
            this.cmbOdenis.Size = new System.Drawing.Size(176, 26);

            this.lblOdenilmis.AutoSize = true;
            this.lblOdenilmis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOdenilmis.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOdenilmis.Location = new System.Drawing.Point(216, 108);
            this.lblOdenilmis.Text = "Ödənilmiş məbləğ";

            this.numOdenilmis.DecimalPlaces = 2;
            this.numOdenilmis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numOdenilmis.Location = new System.Drawing.Point(216, 130);
            this.numOdenilmis.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numOdenilmis.Size = new System.Drawing.Size(176, 25);
            this.numOdenilmis.ThousandsSeparator = true;
            this.numOdenilmis.ValueChanged += new System.EventHandler(this.numOdenilmis_ValueChanged);

            this.lblQaliq.AutoSize = true;
            this.lblQaliq.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblQaliq.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblQaliq.Location = new System.Drawing.Point(20, 180);
            this.lblQaliq.Text = "Qalan borc: 0.00 AZN";

            this.pnl.Controls.Add(this.lblQonaq);
            this.pnl.Controls.Add(this.lblOtaq);
            this.pnl.Controls.Add(this.lblMebleg);
            this.pnl.Controls.Add(this.lblOdenis);
            this.pnl.Controls.Add(this.cmbOdenis);
            this.pnl.Controls.Add(this.lblOdenilmis);
            this.pnl.Controls.Add(this.numOdenilmis);
            this.pnl.Controls.Add(this.lblQaliq);

            this.btnYaddaSaxla.Location = new System.Drawing.Point(180, 356);
            this.btnYaddaSaxla.Size = new System.Drawing.Size(150, 40);
            this.btnYaddaSaxla.Text = "Yadda saxla";
            this.btnYaddaSaxla.Click += new System.EventHandler(this.btnYaddaSaxla_Click);

            this.btnLegv.Location = new System.Drawing.Point(342, 356);
            this.btnLegv.Size = new System.Drawing.Size(94, 40);
            this.btnLegv.Text = "Ləğv et";
            this.btnLegv.Click += new System.EventHandler(this.btnLegv_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(460, 418);
            this.Controls.Add(this.lblBasliq);
            this.Controls.Add(this.pnl);
            this.Controls.Add(this.btnYaddaSaxla);
            this.Controls.Add(this.btnLegv);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OdenisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ödəniş əməliyyatı";
            this.Load += new System.EventHandler(this.OdenisForm_Load);

            this.pnl.ResumeLayout(false);
            this.pnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOdenilmis)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBasliq;
        private System.Windows.Forms.Panel pnl;
        private System.Windows.Forms.Label lblQonaq, lblOtaq, lblMebleg, lblOdenis, lblOdenilmis, lblQaliq;
        private System.Windows.Forms.ComboBox cmbOdenis;
        private System.Windows.Forms.NumericUpDown numOdenilmis;
        private System.Windows.Forms.Button btnYaddaSaxla, btnLegv;
    }
}
