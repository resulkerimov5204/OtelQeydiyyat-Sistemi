namespace OtelQeydiyyatSistemi
{
    partial class QeydiyyatForm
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
            this.components = new System.ComponentModel.Container();

            this.lblBasliq = new System.Windows.Forms.Label();
            this.lblAltBasliq = new System.Windows.Forms.Label();

            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblFin = new System.Windows.Forms.Label();
            this.txtFin = new System.Windows.Forms.TextBox();
            this.lblOtaq = new System.Windows.Forms.Label();
            this.cmbOtaq = new System.Windows.Forms.ComboBox();
            this.lblGiris = new System.Windows.Forms.Label();
            this.dtpGiris = new System.Windows.Forms.DateTimePicker();
            this.lblCixis = new System.Windows.Forms.Label();
            this.dtpCixis = new System.Windows.Forms.DateTimePicker();
            this.lblQonaqSayi = new System.Windows.Forms.Label();
            this.numQonaq = new System.Windows.Forms.NumericUpDown();
            this.lblXidmetler = new System.Windows.Forms.Label();
            this.chkSeher = new System.Windows.Forms.CheckBox();
            this.chkGece = new System.Windows.Forms.CheckBox();
            this.chkWiFi = new System.Windows.Forms.CheckBox();
            this.lblQeyd = new System.Windows.Forms.Label();
            this.rtbQeyd = new System.Windows.Forms.RichTextBox();
            this.lblOdenis = new System.Windows.Forms.Label();
            this.cmbOdenis = new System.Windows.Forms.ComboBox();
            this.lblOdenilmis = new System.Windows.Forms.Label();
            this.numOdenilmis = new System.Windows.Forms.NumericUpDown();
            this.lblQaliq = new System.Windows.Forms.Label();
            this.lblMebleg = new System.Windows.Forms.Label();
            this.lblMeblegDetal = new System.Windows.Forms.Label();
            this.btnQeydiyyat = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblMesaj = new System.Windows.Forms.Label();

            this.pnlGrid = new System.Windows.Forms.Panel();
            this.txtAxtar = new System.Windows.Forms.TextBox();
            this.lblSay = new System.Windows.Forms.Label();
            this.dgvQonaqlar = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQonaq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOtaq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTip = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiris = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCixis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGece = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMebleg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSecim = new System.Windows.Forms.Label();
            this.lblGelir = new System.Windows.Forms.Label();
            this.lblIpucu = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);

            // ---------- BAŞLIQ ----------
            this.lblBasliq.AutoSize = true;
            this.lblBasliq.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBasliq.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBasliq.Location = new System.Drawing.Point(24, 14);
            this.lblBasliq.Text = "Qonaq Qeydiyyatı";

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAltBasliq.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAltBasliq.Location = new System.Drawing.Point(26, 46);
            this.lblAltBasliq.Text = "Yeni qonaq qeydiyyatdan keçirin, məlumatları redaktə edin və ya silin.";

            // ---------- SOL FORM PANELİ ----------
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Location = new System.Drawing.Point(24, 80);
            this.pnlForm.Size = new System.Drawing.Size(400, 780);

            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAd.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblAd.Location = new System.Drawing.Point(20, 16);
            this.lblAd.Text = "Ad *";

            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSoyad.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSoyad.Location = new System.Drawing.Point(188, 16);
            this.lblSoyad.Text = "Soyad *";

            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefon.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTelefon.Location = new System.Drawing.Point(20, 80);
            this.lblTelefon.Text = "Telefon *";

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblEmail.Location = new System.Drawing.Point(188, 80);
            this.lblEmail.Text = "E-poçt";

            this.lblFin.AutoSize = true;
            this.lblFin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFin.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblFin.Location = new System.Drawing.Point(20, 144);
            this.lblFin.Text = "FİN nömrəsi";

            this.lblOtaq.AutoSize = true;
            this.lblOtaq.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOtaq.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOtaq.Location = new System.Drawing.Point(20, 208);
            this.lblOtaq.Text = "Otaq *";

            this.lblGiris.AutoSize = true;
            this.lblGiris.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGiris.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblGiris.Location = new System.Drawing.Point(20, 272);
            this.lblGiris.Text = "Giriş tarixi *";

            this.lblCixis.AutoSize = true;
            this.lblCixis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCixis.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCixis.Location = new System.Drawing.Point(188, 272);
            this.lblCixis.Text = "Çıxış tarixi *";

            this.lblQonaqSayi.AutoSize = true;
            this.lblQonaqSayi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQonaqSayi.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblQonaqSayi.Location = new System.Drawing.Point(20, 336);
            this.lblQonaqSayi.Text = "Qonaq sayı *";

            this.lblXidmetler.AutoSize = true;
            this.lblXidmetler.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblXidmetler.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblXidmetler.Location = new System.Drawing.Point(120, 336);
            this.lblXidmetler.Text = "Əlavə xidmətlər";

            this.lblQeyd.AutoSize = true;
            this.lblQeyd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQeyd.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblQeyd.Location = new System.Drawing.Point(20, 420);
            this.lblQeyd.Text = "Qeyd";

            this.pnlForm.Controls.Add(this.lblAd);
            this.pnlForm.Controls.Add(this.lblSoyad);
            this.pnlForm.Controls.Add(this.lblTelefon);
            this.pnlForm.Controls.Add(this.lblEmail);
            this.pnlForm.Controls.Add(this.lblFin);
            this.pnlForm.Controls.Add(this.lblOtaq);
            this.pnlForm.Controls.Add(this.lblGiris);
            this.pnlForm.Controls.Add(this.lblCixis);
            this.pnlForm.Controls.Add(this.lblQonaqSayi);
            this.pnlForm.Controls.Add(this.lblXidmetler);
            this.pnlForm.Controls.Add(this.lblQeyd);

            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAd.Location = new System.Drawing.Point(20, 38);
            this.txtAd.MaxLength = 50;
            this.txtAd.PlaceholderText = "Məs: Əli";
            this.txtAd.Size = new System.Drawing.Size(156, 25);

            this.txtSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoyad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSoyad.Location = new System.Drawing.Point(188, 38);
            this.txtSoyad.MaxLength = 50;
            this.txtSoyad.PlaceholderText = "Məs: Məmmədov";
            this.txtSoyad.Size = new System.Drawing.Size(156, 25);

            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelefon.Location = new System.Drawing.Point(20, 102);
            this.txtTelefon.MaxLength = 13;
            this.txtTelefon.PlaceholderText = "070-827-79-16";
            this.txtTelefon.Size = new System.Drawing.Size(156, 25);
            this.txtTelefon.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTelefon_KeyPress);
            this.txtTelefon.TextChanged += new System.EventHandler(this.txtTelefon_TextChanged);
            this.txtTelefon.Leave += new System.EventHandler(this.txtTelefon_Leave);

            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(188, 102);
            this.txtEmail.MaxLength = 80;
            this.txtEmail.PlaceholderText = "ad@mail.com";
            this.txtEmail.Size = new System.Drawing.Size(156, 25);
            this.txtEmail.Leave += new System.EventHandler(this.txtEmail_Leave);

            this.txtFin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFin.Location = new System.Drawing.Point(20, 166);
            this.txtFin.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtFin.MaxLength = 7;
            this.txtFin.PlaceholderText = "Məs: 5AB1CD2";
            this.txtFin.Size = new System.Drawing.Size(324, 25);
            this.txtFin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFin_KeyPress);
            this.txtFin.TextChanged += new System.EventHandler(this.txtFin_TextChanged);
            this.txtFin.Leave += new System.EventHandler(this.txtFin_Leave);

            this.cmbOtaq.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOtaq.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOtaq.Location = new System.Drawing.Point(20, 230);
            this.cmbOtaq.Size = new System.Drawing.Size(324, 25);
            this.cmbOtaq.SelectedIndexChanged += new System.EventHandler(this.cmbOtaq_SelectedIndexChanged);

            this.dtpGiris.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpGiris.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpGiris.CustomFormat = "dd.MM.yyyy";
            this.dtpGiris.Location = new System.Drawing.Point(20, 294);
            this.dtpGiris.Size = new System.Drawing.Size(150, 25);
            this.dtpGiris.ValueChanged += new System.EventHandler(this.dtpGiris_ValueChanged);

            this.dtpCixis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpCixis.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCixis.CustomFormat = "dd.MM.yyyy";
            this.dtpCixis.Location = new System.Drawing.Point(188, 294);
            this.dtpCixis.Size = new System.Drawing.Size(156, 25);
            this.dtpCixis.ValueChanged += new System.EventHandler(this.dtpCixis_ValueChanged);

            this.numQonaq.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numQonaq.Location = new System.Drawing.Point(20, 358);
            this.numQonaq.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            this.numQonaq.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQonaq.Size = new System.Drawing.Size(86, 25);
            this.numQonaq.Value = new decimal(new int[] { 2, 0, 0, 0 });

            this.chkSeher.AutoSize = true;
            this.chkSeher.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSeher.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.chkSeher.Location = new System.Drawing.Point(120, 362);
            this.chkSeher.Text = "Səhər yeməyi";
            this.chkSeher.CheckedChanged += new System.EventHandler(this.XidmetDeyisdi);

            this.chkGece.AutoSize = true;
            this.chkGece.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkGece.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.chkGece.Location = new System.Drawing.Point(120, 388);
            this.chkGece.Text = "Gecə yeməyi";
            this.chkGece.CheckedChanged += new System.EventHandler(this.XidmetDeyisdi);

            this.chkWiFi.AutoSize = true;
            this.chkWiFi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkWiFi.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.chkWiFi.Location = new System.Drawing.Point(224, 362);
            this.chkWiFi.Text = "Wi-Fi";
            this.chkWiFi.CheckedChanged += new System.EventHandler(this.XidmetDeyisdi);

            this.rtbQeyd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbQeyd.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rtbQeyd.Location = new System.Drawing.Point(20, 442);
            this.rtbQeyd.MaxLength = 250;
            this.rtbQeyd.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbQeyd.Size = new System.Drawing.Size(324, 54);

            this.lblOdenis.AutoSize = true;
            this.lblOdenis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOdenis.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOdenis.Location = new System.Drawing.Point(20, 504);
            this.lblOdenis.Text = "Ödəniş üsulu";

            this.cmbOdenis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdenis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOdenis.Location = new System.Drawing.Point(20, 526);
            this.cmbOdenis.Size = new System.Drawing.Size(156, 25);

            this.lblOdenilmis.AutoSize = true;
            this.lblOdenilmis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOdenilmis.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOdenilmis.Location = new System.Drawing.Point(188, 504);
            this.lblOdenilmis.Text = "Ödənilmiş məbləğ";

            this.numOdenilmis.DecimalPlaces = 2;
            this.numOdenilmis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numOdenilmis.Location = new System.Drawing.Point(188, 526);
            this.numOdenilmis.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numOdenilmis.Size = new System.Drawing.Size(156, 25);
            this.numOdenilmis.ThousandsSeparator = true;
            this.numOdenilmis.ValueChanged += new System.EventHandler(this.OdenisDeyisdi);

            this.lblQaliq.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblQaliq.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblQaliq.Location = new System.Drawing.Point(20, 560);
            this.lblQaliq.Size = new System.Drawing.Size(324, 22);
            this.lblQaliq.Text = "Qalan borc: 0.00 AZN";

            this.lblMebleg.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblMebleg.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblMebleg.Location = new System.Drawing.Point(20, 590);
            this.lblMebleg.Size = new System.Drawing.Size(324, 28);
            this.lblMebleg.Text = "Məbləğ: 0.00 AZN";

            this.lblMeblegDetal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMeblegDetal.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblMeblegDetal.Location = new System.Drawing.Point(20, 618);
            this.lblMeblegDetal.Size = new System.Drawing.Size(324, 22);
            this.lblMeblegDetal.Text = "Otaq seçin və tarixləri qeyd edin.";

            this.btnQeydiyyat.Location = new System.Drawing.Point(20, 648);
            this.btnQeydiyyat.Size = new System.Drawing.Size(156, 42);
            this.btnQeydiyyat.Text = "Qeydiyyat";
            this.btnQeydiyyat.Click += new System.EventHandler(this.btnQeydiyyat_Click);

            this.btnYenile.Location = new System.Drawing.Point(188, 648);
            this.btnYenile.Size = new System.Drawing.Size(156, 42);
            this.btnYenile.Text = "Yenilə";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.btnSil.Location = new System.Drawing.Point(20, 698);
            this.btnSil.Size = new System.Drawing.Size(156, 40);
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.Location = new System.Drawing.Point(188, 698);
            this.btnTemizle.Size = new System.Drawing.Size(156, 40);
            this.btnTemizle.Text = "Təmizlə";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.lblMesaj.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMesaj.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblMesaj.Location = new System.Drawing.Point(20, 746);
            this.lblMesaj.Size = new System.Drawing.Size(324, 22);
            this.lblMesaj.Text = "";

            this.pnlForm.Controls.Add(this.txtAd);
            this.pnlForm.Controls.Add(this.txtSoyad);
            this.pnlForm.Controls.Add(this.txtTelefon);
            this.pnlForm.Controls.Add(this.txtEmail);
            this.pnlForm.Controls.Add(this.txtFin);
            this.pnlForm.Controls.Add(this.cmbOtaq);
            this.pnlForm.Controls.Add(this.dtpGiris);
            this.pnlForm.Controls.Add(this.dtpCixis);
            this.pnlForm.Controls.Add(this.numQonaq);
            this.pnlForm.Controls.Add(this.chkSeher);
            this.pnlForm.Controls.Add(this.chkGece);
            this.pnlForm.Controls.Add(this.chkWiFi);
            this.pnlForm.Controls.Add(this.rtbQeyd);
            this.pnlForm.Controls.Add(this.lblOdenis);
            this.pnlForm.Controls.Add(this.cmbOdenis);
            this.pnlForm.Controls.Add(this.lblOdenilmis);
            this.pnlForm.Controls.Add(this.numOdenilmis);
            this.pnlForm.Controls.Add(this.lblQaliq);
            this.pnlForm.Controls.Add(this.lblMebleg);
            this.pnlForm.Controls.Add(this.lblMeblegDetal);
            this.pnlForm.Controls.Add(this.btnQeydiyyat);
            this.pnlForm.Controls.Add(this.btnYenile);
            this.pnlForm.Controls.Add(this.btnSil);
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.pnlForm.Controls.Add(this.lblMesaj);

            // ---------- SAĞ PANEL (CƏDVƏL) ----------
            this.pnlGrid.BackColor = System.Drawing.Color.White;
            this.pnlGrid.Location = new System.Drawing.Point(440, 80);
            this.pnlGrid.Size = new System.Drawing.Size(716, 780);

            this.txtAxtar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAxtar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAxtar.Location = new System.Drawing.Point(20, 18);
            this.txtAxtar.PlaceholderText = "Ad, soyad, otaq və ya telefon ilə axtar...";
            this.txtAxtar.Size = new System.Drawing.Size(380, 25);
            this.txtAxtar.TextChanged += new System.EventHandler(this.txtAxtar_TextChanged);

            this.lblSay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSay.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSay.Location = new System.Drawing.Point(410, 22);
            this.lblSay.Size = new System.Drawing.Size(286, 20);
            this.lblSay.Text = "Ümumi: 0 qeydiyyat";
            this.lblSay.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.FillWeight = 32F;
            this.colId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colQonaq.HeaderText = "Qonaq";
            this.colQonaq.Name = "colQonaq";
            this.colQonaq.FillWeight = 95F;
            this.colQonaq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFin.HeaderText = "FIN";
            this.colFin.Name = "colFin";
            this.colFin.FillWeight = 55F;
            this.colFin.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOtaq.HeaderText = "Otaq";
            this.colOtaq.Name = "colOtaq";
            this.colOtaq.FillWeight = 45F;
            this.colOtaq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTip.HeaderText = "Tip";
            this.colTip.Name = "colTip";
            this.colTip.FillWeight = 65F;
            this.colTip.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            this.colGece.FillWeight = 38F;
            this.colGece.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMebleg.HeaderText = "Məbləğ";
            this.colMebleg.Name = "colMebleg";
            this.colMebleg.FillWeight = 72F;
            this.colMebleg.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.FillWeight = 70F;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.dgvQonaqlar.Location = new System.Drawing.Point(20, 58);
            this.dgvQonaqlar.Name = "dgvQonaqlar";
            this.dgvQonaqlar.Size = new System.Drawing.Size(676, 600);
            this.dgvQonaqlar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colQonaq, this.colFin, this.colOtaq, this.colTip, this.colGiris, this.colCixis, this.colGece, this.colMebleg, this.colStatus });
            this.dgvQonaqlar.SelectionChanged += new System.EventHandler(this.dgvQonaqlar_SelectionChanged);

            this.lblSecim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSecim.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblSecim.Location = new System.Drawing.Point(20, 670);
            this.lblSecim.Size = new System.Drawing.Size(676, 22);
            this.lblSecim.Text = "Seçilmiş qonaq: yoxdur";

            this.lblGelir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGelir.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblGelir.Location = new System.Drawing.Point(20, 698);
            this.lblGelir.Size = new System.Drawing.Size(676, 22);
            this.lblGelir.Text = "Ümumi gəlir: 0.00 AZN";

            this.lblIpucu.AutoSize = true;
            this.lblIpucu.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblIpucu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblIpucu.Location = new System.Drawing.Point(20, 726);
            this.lblIpucu.Text = "Məlumatları dəyişmək və ya silmək üçün cədvəldən qonaq seçin.";

            this.pnlGrid.Controls.Add(this.txtAxtar);
            this.pnlGrid.Controls.Add(this.lblSay);
            this.pnlGrid.Controls.Add(this.dgvQonaqlar);
            this.pnlGrid.Controls.Add(this.lblSecim);
            this.pnlGrid.Controls.Add(this.lblGelir);
            this.pnlGrid.Controls.Add(this.lblIpucu);

            // ---------- ERROR PROVIDER ----------
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;

            // ---------- FORM ----------
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1180, 880);
            this.Controls.Add(this.lblBasliq);
            this.Controls.Add(this.lblAltBasliq);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlGrid);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "QeydiyyatForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Qonaq Qeydiyyatı — Otel Sistemi";
            this.Load += new System.EventHandler(this.QeydiyyatForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numQonaq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOdenilmis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQonaqlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.pnlForm.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.SuspendLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            this.pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQonaq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOdenilmis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQonaqlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
        }

        #endregion

        private System.Windows.Forms.Label lblBasliq, lblAltBasliq;
        private System.Windows.Forms.Panel pnlForm, pnlGrid;
        private System.Windows.Forms.Label lblAd, lblSoyad, lblTelefon, lblEmail, lblFin, lblOtaq, lblGiris, lblCixis;
        private System.Windows.Forms.Label lblQonaqSayi, lblXidmetler, lblQeyd, lblMesaj;
        private System.Windows.Forms.TextBox txtAd, txtSoyad, txtTelefon, txtEmail, txtFin, txtAxtar;
        private System.Windows.Forms.ComboBox cmbOtaq;
        private System.Windows.Forms.DateTimePicker dtpGiris, dtpCixis;
        private System.Windows.Forms.NumericUpDown numQonaq;
        private System.Windows.Forms.CheckBox chkSeher, chkGece, chkWiFi;
        private System.Windows.Forms.RichTextBox rtbQeyd;
        private System.Windows.Forms.Label lblOdenis, lblOdenilmis, lblQaliq;
        private System.Windows.Forms.ComboBox cmbOdenis;
        private System.Windows.Forms.NumericUpDown numOdenilmis;
        private System.Windows.Forms.Label lblMebleg, lblMeblegDetal;
        private System.Windows.Forms.Button btnQeydiyyat, btnYenile, btnSil, btnTemizle;
        private System.Windows.Forms.Label lblSay, lblSecim, lblGelir, lblIpucu;
        private System.Windows.Forms.DataGridView dgvQonaqlar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId, colQonaq, colFin, colOtaq, colTip, colGiris, colCixis, colGece, colMebleg, colStatus;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
