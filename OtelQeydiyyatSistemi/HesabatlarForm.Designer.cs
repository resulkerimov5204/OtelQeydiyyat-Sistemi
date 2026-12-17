namespace OtelQeydiyyatSistemi
{
    partial class HesabatlarForm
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

            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblSon = new System.Windows.Forms.Label();
            this.dtpSon = new System.Windows.Forms.DateTimePicker();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnFiltr = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lblNetice = new System.Windows.Forms.Label();

            this.pnlKart1 = new System.Windows.Forms.Panel();
            this.lblKart1Title = new System.Windows.Forms.Label();
            this.lblKartQonaq = new System.Windows.Forms.Label();
            this.pnlKart2 = new System.Windows.Forms.Panel();
            this.lblKart2Title = new System.Windows.Forms.Label();
            this.lblKartGece = new System.Windows.Forms.Label();
            this.pnlKart3 = new System.Windows.Forms.Panel();
            this.lblKart3Title = new System.Windows.Forms.Label();
            this.lblKartGelir = new System.Windows.Forms.Label();
            this.pnlKart4 = new System.Windows.Forms.Panel();
            this.lblKart4Title = new System.Windows.Forms.Label();
            this.lblKartOrta = new System.Windows.Forms.Label();

            this.pnlChart = new System.Windows.Forms.Panel();
            this.dgvHesabat = new System.Windows.Forms.DataGridView();
            this.colQonaq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOtaq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiris = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCixis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGece = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMebleg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.lblXulase = new System.Windows.Forms.Label();
            this.btnIxrac = new System.Windows.Forms.Button();
            this.btnCap = new System.Windows.Forms.Button();
            this.btnBagla = new System.Windows.Forms.Button();

            // ---------- BAŞLIQ ----------
            this.lblBasliq.AutoSize = true;
            this.lblBasliq.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBasliq.Location = new System.Drawing.Point(24, 14);
            this.lblBasliq.Text = "Hesabatlar";

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAltBasliq.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAltBasliq.Location = new System.Drawing.Point(26, 46);
            this.lblAltBasliq.Text = "Tarix aralığı və status üzrə qonaq hesabatı, gəlir statistikası, ixrac və çap.";

            // ---------- FİLTR PANELİ ----------
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Location = new System.Drawing.Point(24, 80);
            this.pnlFilter.Size = new System.Drawing.Size(1132, 66);

            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBaslangic.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBaslangic.Location = new System.Drawing.Point(16, 8);
            this.lblBaslangic.Text = "Başlanğıc tarix";

            this.dtpBaslangic.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBaslangic.CustomFormat = "dd.MM.yyyy";
            this.dtpBaslangic.Location = new System.Drawing.Point(16, 28);
            this.dtpBaslangic.Size = new System.Drawing.Size(150, 24);

            this.lblSon.AutoSize = true;
            this.lblSon.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSon.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSon.Location = new System.Drawing.Point(180, 8);
            this.lblSon.Text = "Son tarix";

            this.dtpSon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpSon.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSon.CustomFormat = "dd.MM.yyyy";
            this.dtpSon.Location = new System.Drawing.Point(180, 28);
            this.dtpSon.Size = new System.Drawing.Size(150, 24);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatus.Location = new System.Drawing.Point(344, 8);
            this.lblStatus.Text = "Status";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStatus.Items.AddRange(new object[] { "Hamısı", "Gözləyir", "Aktiv", "Çıxış etdi" });
            this.cmbStatus.Location = new System.Drawing.Point(344, 28);
            this.cmbStatus.Size = new System.Drawing.Size(150, 24);

            this.btnFiltr.Location = new System.Drawing.Point(520, 25);
            this.btnFiltr.Size = new System.Drawing.Size(120, 32);
            this.btnFiltr.Text = "Filtrə";
            this.btnFiltr.Click += new System.EventHandler(this.btnFiltr_Click);

            this.btnSifirla.Location = new System.Drawing.Point(650, 25);
            this.btnSifirla.Size = new System.Drawing.Size(120, 32);
            this.btnSifirla.Text = "Sıfırla";
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);

            this.lblNetice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNetice.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNetice.Location = new System.Drawing.Point(800, 22);
            this.lblNetice.Size = new System.Drawing.Size(316, 20);
            this.lblNetice.Text = "Nəticə: 0 qeydiyyat";
            this.lblNetice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlFilter.Controls.Add(this.lblBaslangic);
            this.pnlFilter.Controls.Add(this.dtpBaslangic);
            this.pnlFilter.Controls.Add(this.lblSon);
            this.pnlFilter.Controls.Add(this.dtpSon);
            this.pnlFilter.Controls.Add(this.lblStatus);
            this.pnlFilter.Controls.Add(this.cmbStatus);
            this.pnlFilter.Controls.Add(this.btnFiltr);
            this.pnlFilter.Controls.Add(this.btnSifirla);
            this.pnlFilter.Controls.Add(this.lblNetice);

            // ---------- STATİSTİKA KARTLARI ----------
            this.pnlKart1.BackColor = System.Drawing.Color.White;
            this.pnlKart1.Location = new System.Drawing.Point(24, 156);
            this.pnlKart1.Size = new System.Drawing.Size(271, 88);
            this.lblKart1Title.AutoSize = true;
            this.lblKart1Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKart1Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKart1Title.Location = new System.Drawing.Point(14, 12);
            this.lblKart1Title.Text = "Qonaq sayı";
            this.lblKartQonaq.AutoSize = true;
            this.lblKartQonaq.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKartQonaq.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKartQonaq.Location = new System.Drawing.Point(12, 34);
            this.lblKartQonaq.Text = "0";
            this.pnlKart1.Controls.Add(this.lblKart1Title);
            this.pnlKart1.Controls.Add(this.lblKartQonaq);

            this.pnlKart2.BackColor = System.Drawing.Color.White;
            this.pnlKart2.Location = new System.Drawing.Point(311, 156);
            this.pnlKart2.Size = new System.Drawing.Size(271, 88);
            this.lblKart2Title.AutoSize = true;
            this.lblKart2Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKart2Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKart2Title.Location = new System.Drawing.Point(14, 12);
            this.lblKart2Title.Text = "Gecə sayı";
            this.lblKartGece.AutoSize = true;
            this.lblKartGece.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKartGece.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKartGece.Location = new System.Drawing.Point(12, 34);
            this.lblKartGece.Text = "0";
            this.pnlKart2.Controls.Add(this.lblKart2Title);
            this.pnlKart2.Controls.Add(this.lblKartGece);

            this.pnlKart3.BackColor = System.Drawing.Color.White;
            this.pnlKart3.Location = new System.Drawing.Point(598, 156);
            this.pnlKart3.Size = new System.Drawing.Size(271, 88);
            this.lblKart3Title.AutoSize = true;
            this.lblKart3Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKart3Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKart3Title.Location = new System.Drawing.Point(14, 12);
            this.lblKart3Title.Text = "Ümumi gəlir";
            this.lblKartGelir.AutoSize = true;
            this.lblKartGelir.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblKartGelir.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblKartGelir.Location = new System.Drawing.Point(12, 38);
            this.lblKartGelir.Text = "0.00 AZN";
            this.pnlKart3.Controls.Add(this.lblKart3Title);
            this.pnlKart3.Controls.Add(this.lblKartGelir);

            this.pnlKart4.BackColor = System.Drawing.Color.White;
            this.pnlKart4.Location = new System.Drawing.Point(885, 156);
            this.pnlKart4.Size = new System.Drawing.Size(271, 88);
            this.lblKart4Title.AutoSize = true;
            this.lblKart4Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKart4Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKart4Title.Location = new System.Drawing.Point(14, 12);
            this.lblKart4Title.Text = "Orta gecəlik gəlir";
            this.lblKartOrta.AutoSize = true;
            this.lblKartOrta.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblKartOrta.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKartOrta.Location = new System.Drawing.Point(12, 38);
            this.lblKartOrta.Text = "0.00 AZN";
            this.pnlKart4.Controls.Add(this.lblKart4Title);
            this.pnlKart4.Controls.Add(this.lblKartOrta);

            // ---------- DİAQRAM PANELİ ----------
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Location = new System.Drawing.Point(24, 256);
            this.pnlChart.Size = new System.Drawing.Size(540, 368);
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);

            // ---------- CƏDVƏL ----------
            this.colQonaq.HeaderText = "Qonaq";
            this.colQonaq.Name = "colQonaq";
            this.colQonaq.FillWeight = 100F;
            this.colQonaq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFin.HeaderText = "FIN";
            this.colFin.Name = "colFin";
            this.colFin.FillWeight = 66F;
            this.colFin.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOtaq.HeaderText = "Otaq";
            this.colOtaq.Name = "colOtaq";
            this.colOtaq.FillWeight = 44F;
            this.colOtaq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colGiris.HeaderText = "Giriş";
            this.colGiris.Name = "colGiris";
            this.colGiris.FillWeight = 62F;
            this.colGiris.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCixis.HeaderText = "Çıxış";
            this.colCixis.Name = "colCixis";
            this.colCixis.FillWeight = 62F;
            this.colCixis.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colGece.HeaderText = "Gecə";
            this.colGece.Name = "colGece";
            this.colGece.FillWeight = 38F;
            this.colGece.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMebleg.HeaderText = "Məbləğ";
            this.colMebleg.Name = "colMebleg";
            this.colMebleg.FillWeight = 66F;
            this.colMebleg.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.FillWeight = 72F;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.dgvHesabat.Location = new System.Drawing.Point(580, 256);
            this.dgvHesabat.Name = "dgvHesabat";
            this.dgvHesabat.Size = new System.Drawing.Size(576, 368);
            this.dgvHesabat.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colQonaq, this.colFin, this.colOtaq, this.colGiris, this.colCixis, this.colGece, this.colMebleg, this.colStatus });

            // ---------- ALT HİSSƏ ----------
            this.lblXulase.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblXulase.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblXulase.Location = new System.Drawing.Point(24, 638);
            this.lblXulase.Size = new System.Drawing.Size(700, 22);
            this.lblXulase.Text = "Seçilmiş dövr üzrə məlumat yoxdur.";

            this.btnIxrac.Location = new System.Drawing.Point(760, 632);
            this.btnIxrac.Size = new System.Drawing.Size(126, 38);
            this.btnIxrac.Text = "TXT ixrac";
            this.btnIxrac.Click += new System.EventHandler(this.btnIxrac_Click);

            this.btnCap.Location = new System.Drawing.Point(898, 632);
            this.btnCap.Size = new System.Drawing.Size(126, 38);
            this.btnCap.Text = "Çap et";
            this.btnCap.Click += new System.EventHandler(this.btnCap_Click);

            this.btnBagla.Location = new System.Drawing.Point(1036, 632);
            this.btnBagla.Size = new System.Drawing.Size(120, 38);
            this.btnBagla.Text = "Bağla";
            this.btnBagla.Click += new System.EventHandler(this.btnBagla_Click);

            // ---------- FORM ----------
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1180, 700);
            this.Controls.Add(this.lblBasliq);
            this.Controls.Add(this.lblAltBasliq);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlKart1);
            this.Controls.Add(this.pnlKart2);
            this.Controls.Add(this.pnlKart3);
            this.Controls.Add(this.pnlKart4);
            this.Controls.Add(this.pnlChart);
            this.Controls.Add(this.dgvHesabat);
            this.Controls.Add(this.lblXulase);
            this.Controls.Add(this.btnIxrac);
            this.Controls.Add(this.btnCap);
            this.Controls.Add(this.btnBagla);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HesabatlarForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hesabatlar — Otel Sistemi";
            this.Load += new System.EventHandler(this.HesabatlarForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesabat)).BeginInit();
            this.pnlFilter.SuspendLayout();
            this.pnlKart1.SuspendLayout();
            this.pnlKart2.SuspendLayout();
            this.pnlKart3.SuspendLayout();
            this.pnlKart4.SuspendLayout();
            this.SuspendLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlKart1.ResumeLayout(false);
            this.pnlKart1.PerformLayout();
            this.pnlKart2.ResumeLayout(false);
            this.pnlKart2.PerformLayout();
            this.pnlKart3.ResumeLayout(false);
            this.pnlKart3.PerformLayout();
            this.pnlKart4.ResumeLayout(false);
            this.pnlKart4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesabat)).EndInit();
        }

        #endregion

        private System.Windows.Forms.Label lblBasliq, lblAltBasliq;
        private System.Windows.Forms.Panel pnlFilter, pnlKart1, pnlKart2, pnlKart3, pnlKart4, pnlChart;
        private System.Windows.Forms.Label lblBaslangic, lblSon, lblStatus, lblNetice;
        private System.Windows.Forms.DateTimePicker dtpBaslangic, dtpSon;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnFiltr, btnSifirla, btnIxrac, btnCap, btnBagla;
        private System.Windows.Forms.Label lblKart1Title, lblKart2Title, lblKart3Title, lblKart4Title;
        private System.Windows.Forms.Label lblKartQonaq, lblKartGece, lblKartGelir, lblKartOrta, lblXulase;
        private System.Windows.Forms.DataGridView dgvHesabat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQonaq, colFin, colOtaq, colGiris, colCixis, colGece, colMebleg, colStatus;
    }
}
