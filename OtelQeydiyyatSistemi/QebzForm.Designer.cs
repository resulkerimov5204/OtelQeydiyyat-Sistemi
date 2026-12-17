namespace OtelQeydiyyatSistemi
{
    partial class QebzForm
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
            this.rtbQebz = new System.Windows.Forms.RichTextBox();
            this.btnCap = new System.Windows.Forms.Button();
            this.btnSaxla = new System.Windows.Forms.Button();
            this.btnBagla = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.rtbQebz.BackColor = System.Drawing.Color.White;
            this.rtbQebz.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbQebz.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.rtbQebz.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.rtbQebz.Location = new System.Drawing.Point(24, 24);
            this.rtbQebz.Name = "rtbQebz";
            this.rtbQebz.ReadOnly = true;
            this.rtbQebz.Size = new System.Drawing.Size(532, 552);
            this.rtbQebz.TabIndex = 0;
            this.rtbQebz.TabStop = false;
            this.rtbQebz.Text = "";

            this.btnCap.Location = new System.Drawing.Point(24, 596);
            this.btnCap.Size = new System.Drawing.Size(150, 40);
            this.btnCap.Text = "Çap et";
            this.btnCap.Click += new System.EventHandler(this.btnCap_Click);

            this.btnSaxla.Location = new System.Drawing.Point(186, 596);
            this.btnSaxla.Size = new System.Drawing.Size(150, 40);
            this.btnSaxla.Text = "Saxla";
            this.btnSaxla.Click += new System.EventHandler(this.btnSaxla_Click);

            this.btnBagla.Location = new System.Drawing.Point(426, 596);
            this.btnBagla.Size = new System.Drawing.Size(130, 40);
            this.btnBagla.Text = "Bağla";
            this.btnBagla.Click += new System.EventHandler(this.btnBagla_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(580, 656);
            this.Controls.Add(this.rtbQebz);
            this.Controls.Add(this.btnCap);
            this.Controls.Add(this.btnSaxla);
            this.Controls.Add(this.btnBagla);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "QebzForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Qəbz — Otel Sistemi";
            this.Load += new System.EventHandler(this.QebzForm_Load);

            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbQebz;
        private System.Windows.Forms.Button btnCap, btnSaxla, btnBagla;
    }
}
