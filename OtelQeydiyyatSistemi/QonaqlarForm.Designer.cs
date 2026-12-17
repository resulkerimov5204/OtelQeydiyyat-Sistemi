namespace OtelQeydiyyatSistemi
{
    partial class QonaqlarForm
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
            this.pnlMain = new System.Windows.Forms.Panel();
            this.txtAxtar = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblSay = new System.Windows.Forms.Label();
            this.dgvQonaqlar = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQonaq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOtaq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiris = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCixis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGece = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMebleg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOdenis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOdenilmis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQaliq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSecim = new System.Windows.Forms.Label();
            this.lblXulase = new System.Windows.Forms.Label();
            this.lblMesaj = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnOdenis = new System.Windows.Forms.Button();
            this.btnQebz = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnBagla = new System.Windows.Forms.Button();

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBasliq.Location = new System.Drawing.Point(24, 14);
            this.lblBasliq.Text = "Qonaqlar";

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAltBasliq.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAltBasliq.Location = new System.Drawing.Point(26, 46);
            this.lblAltBasliq.Text = "Bütün qeydiyyatlar, status filtri və qonağın çıxış (checkout) əməliyyatı.";

            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Location = new System.Drawing.Point(24, 80);
            this.pnlMain.Size = new System.Drawing.Size(1132, 680);

            this.txtAxtar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAxtar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAxtar.Location = new System.Drawing.Point(20, 18);
            this.txtAxtar.PlaceholderText = "Ad, soyad, FIN, telefon və ya otaq ilə axtar...";
            this.txtAxtar.Size = new System.Drawing.Size(380, 25);
            this.txtAxtar.TextChanged += new System.EventHandler(this.txtAxtar_TextChanged);

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatus.Location = new System.Drawing.Point(414, 18);
            this.cmbStatus.Size = new System.Drawing.Size(160, 25);
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);

            this.lblSay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSay.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSay.Location = new System.Drawing.Point(590, 22);
            this.lblSay.Size = new System.Drawing.Size(522, 20);
            this.lblSay.Text = "Ümumi: 0 qonaq";
            this.lblSay.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.FillWeight = 30F;
            this.colId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colQonaq.HeaderText = "Qonaq";
            this.colQonaq.Name = "colQonaq";
            this.colQonaq.FillWeight = 100F;
            this.colQonaq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFin.HeaderText = "FIN";
            this.colFin.Name = "colFin";
            this.colFin.FillWeight = 58F;
            this.colFin.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTelefon.HeaderText = "Telefon";
            this.colTelefon.Name = "colTelefon";
            this.colTelefon.FillWeight = 88F;
            this.colTelefon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOtaq.HeaderText = "Otaq";
            this.colOtaq.Name = "colOtaq";
            this.colOtaq.FillWeight = 40F;
            this.colOtaq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colGiris.HeaderText = "Giriş";
            this.colGiris.Name = "colGiris";
            this.colGiris.FillWeight = 65F;
            this.colGiris.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCixis.HeaderText = "Çıxış";
            this.colCixis.Name = "colCixis";
            this.colCixis.FillWeight = 65F;
            this.colCixis.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colGece.HeaderText = "Gecə";
            this.colGece.Name = "colGece";
            this.colGece.FillWeight = 40F;
            this.colGece.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMebleg.HeaderText = "Məbləğ";
            this.colMebleg.Name = "colMebleg";
            this.colMebleg.FillWeight = 65F;
            this.colMebleg.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOdenis.HeaderText = "Ödəniş";
            this.colOdenis.Name = "colOdenis";
            this.colOdenis.FillWeight = 55F;
            this.colOdenis.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOdenilmis.HeaderText = "Ödənilib";
            this.colOdenilmis.Name = "colOdenilmis";
            this.colOdenilmis.FillWeight = 64F;
            this.colOdenilmis.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colQaliq.HeaderText = "Qalıq borc";
            this.colQaliq.Name = "colQaliq";
            this.colQaliq.FillWeight = 64F;
            this.colQaliq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.FillWeight = 68F;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.dgvQonaqlar.Location = new System.Drawing.Point(20, 58);
            this.dgvQonaqlar.Name = "dgvQonaqlar";
            this.dgvQonaqlar.Size = new System.Drawing.Size(1092, 462);
            this.dgvQonaqlar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colQonaq, this.colFin, this.colTelefon, this.colOtaq, this.colGiris, this.colCixis, this.colGece, this.colMebleg, this.colOdenis, this.colOdenilmis, this.colQaliq, this.colStatus });
            this.dgvQonaqlar.SelectionChanged += new System.EventHandler(this.dgvQonaqlar_SelectionChanged);

            this.lblSecim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSecim.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblSecim.Location = new System.Drawing.Point(20, 534);
            this.lblSecim.Size = new System.Drawing.Size(1092, 22);
            this.lblSecim.Text = "Seçilmiş qonaq: yoxdur";

            this.lblXulase.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblXulase.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblXulase.Location = new System.Drawing.Point(20, 560);
            this.lblXulase.Size = new System.Drawing.Size(1092, 22);
            this.lblXulase.Text = "Aktiv: 0   |   Bu gün çıxış: 0   |   Ümumi gəlir: 0.00 AZN";

            this.lblMesaj.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMesaj.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblMesaj.Location = new System.Drawing.Point(20, 586);
            this.lblMesaj.Size = new System.Drawing.Size(1092, 22);
            this.lblMesaj.Text = "";

            this.btnCheckout.Location = new System.Drawing.Point(20, 620);
            this.btnCheckout.Size = new System.Drawing.Size(150, 40);
            this.btnCheckout.Text = "Çıxış et";
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);

            this.btnOdenis.Location = new System.Drawing.Point(182, 620);
            this.btnOdenis.Size = new System.Drawing.Size(150, 40);
            this.btnOdenis.Text = "Ödəniş et";
            this.btnOdenis.Click += new System.EventHandler(this.btnOdenis_Click);

            this.btnQebz.Location = new System.Drawing.Point(344, 620);
            this.btnQebz.Size = new System.Drawing.Size(150, 40);
            this.btnQebz.Text = "Qəbz";
            this.btnQebz.Click += new System.EventHandler(this.btnQebz_Click);

            this.btnSil.Location = new System.Drawing.Point(506, 620);
            this.btnSil.Size = new System.Drawing.Size(130, 40);
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnYenile.Location = new System.Drawing.Point(648, 620);
            this.btnYenile.Size = new System.Drawing.Size(130, 40);
            this.btnYenile.Text = "Yenilə";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.btnBagla.Location = new System.Drawing.Point(972, 620);
            this.btnBagla.Size = new System.Drawing.Size(140, 40);
            this.btnBagla.Text = "Bağla";
            this.btnBagla.Click += new System.EventHandler(this.btnBagla_Click);

            this.pnlMain.Controls.Add(this.txtAxtar);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblSay);
            this.pnlMain.Controls.Add(this.dgvQonaqlar);
            this.pnlMain.Controls.Add(this.lblSecim);
            this.pnlMain.Controls.Add(this.lblXulase);
            this.pnlMain.Controls.Add(this.lblMesaj);
            this.pnlMain.Controls.Add(this.btnCheckout);
            this.pnlMain.Controls.Add(this.btnOdenis);
            this.pnlMain.Controls.Add(this.btnQebz);
            this.pnlMain.Controls.Add(this.btnSil);
            this.pnlMain.Controls.Add(this.btnYenile);
            this.pnlMain.Controls.Add(this.btnBagla);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1180, 786);
            this.Controls.Add(this.lblBasliq);
            this.Controls.Add(this.lblAltBasliq);
            this.Controls.Add(this.pnlMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "QonaqlarForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Qonaqlar — Otel Sistemi";
            this.Load += new System.EventHandler(this.QonaqlarForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQonaqlar)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQonaqlar)).EndInit();
        }

        #endregion

        private System.Windows.Forms.Label lblBasliq, lblAltBasliq;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.TextBox txtAxtar;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblSay;
        private System.Windows.Forms.DataGridView dgvQonaqlar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId, colQonaq, colFin, colTelefon, colOtaq, colGiris, colCixis, colGece, colMebleg, colOdenis, colOdenilmis, colQaliq, colStatus;
        private System.Windows.Forms.Label lblSecim, lblXulase, lblMesaj;
        private System.Windows.Forms.Button btnCheckout, btnOdenis, btnQebz, btnSil, btnYenile, btnBagla;
    }
}
