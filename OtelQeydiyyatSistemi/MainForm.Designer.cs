namespace OtelQeydiyyatSistemi
{
    partial class MainForm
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

            // ---------- yaratma ----------
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.pnlSideLine = new System.Windows.Forms.Panel();
            this.lblMenuCaption = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavQeydiyyat = new System.Windows.Forms.Button();
            this.btnNavQonaqlar = new System.Windows.Forms.Button();
            this.btnNavOtaqlar = new System.Windows.Forms.Button();
            this.btnNavHesabatlar = new System.Windows.Forms.Button();
            this.btnNavHaqqinda = new System.Windows.Forms.Button();
            this.pnlSideLine2 = new System.Windows.Forms.Panel();
            this.pnlSideInfo = new System.Windows.Forms.Panel();
            this.lblSideInfoTitle = new System.Windows.Forms.Label();
            this.lblSideInfoText = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();

            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuIdareetme = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQeydiyyat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQonaqlar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOtaqlar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHesabatlar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAyirici = new System.Windows.Forms.ToolStripSeparator();
            this.menuYenile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAyarlar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDilFont = new System.Windows.Forms.ToolStripMenuItem();
            this.menuKomek = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHaqqinda = new System.Windows.Forms.ToolStripMenuItem();

            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSub = new System.Windows.Forms.Label();
            this.lblTarix = new System.Windows.Forms.Label();
            this.lblSaat = new System.Windows.Forms.Label();
            this.pnlTopLine = new System.Windows.Forms.Panel();

            this.pnlContent = new System.Windows.Forms.Panel();
            this.picBanner = new System.Windows.Forms.PictureBox();
            this.lblBannerTag = new System.Windows.Forms.Label();
            this.lblBannerTitle = new System.Windows.Forms.Label();
            this.lblBannerSub = new System.Windows.Forms.Label();

            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblCard1Title = new System.Windows.Forms.Label();
            this.lblStatQonaq = new System.Windows.Forms.Label();
            this.pnlCard1Icon = new System.Windows.Forms.Panel();
            this.picCard1 = new System.Windows.Forms.PictureBox();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblCard2Title = new System.Windows.Forms.Label();
            this.lblStatBos = new System.Windows.Forms.Label();
            this.pnlCard2Icon = new System.Windows.Forms.Panel();
            this.picCard2 = new System.Windows.Forms.PictureBox();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblCard3Title = new System.Windows.Forms.Label();
            this.lblStatDolu = new System.Windows.Forms.Label();
            this.pnlCard3Icon = new System.Windows.Forms.Panel();
            this.picCard3 = new System.Windows.Forms.PictureBox();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblCard4Title = new System.Windows.Forms.Label();
            this.lblStatBugun = new System.Windows.Forms.Label();
            this.pnlCard4Icon = new System.Windows.Forms.Panel();
            this.picCard4 = new System.Windows.Forms.PictureBox();

            this.lblSectionTitle = new System.Windows.Forms.Label();
            this.dgvSonQeydiyyatlar = new System.Windows.Forms.DataGridView();
            this.colQonaq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOtaq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiris = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCixis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGece = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMebleg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatusSpring = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusMuellif = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusDate = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerClock = new System.Windows.Forms.Timer(this.components);

            // ---------- SIDEBAR ----------
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(11, 79, 74);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(240, 720);
            this.pnlSidebar.TabIndex = 0;

            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(18, 18);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(46, 46);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(74, 16);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Text = "OTEL";

            this.lblBrandSub.AutoSize = true;
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(153, 246, 228);
            this.lblBrandSub.Location = new System.Drawing.Point(76, 44);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Text = "İdarəetmə Sistemi";

            this.pnlSideLine.BackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.pnlSideLine.Location = new System.Drawing.Point(18, 84);
            this.pnlSideLine.Size = new System.Drawing.Size(204, 1);

            this.lblMenuCaption.AutoSize = true;
            this.lblMenuCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblMenuCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMenuCaption.ForeColor = System.Drawing.Color.FromArgb(94, 234, 212);
            this.lblMenuCaption.Location = new System.Drawing.Point(22, 104);
            this.lblMenuCaption.Text = "MENYU";

            // Naviqasiya düymələri
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavQeydiyyat.BackColor = System.Drawing.Color.FromArgb(11, 79, 74);
            this.btnNavQonaqlar.BackColor = System.Drawing.Color.FromArgb(11, 79, 74);
            this.btnNavOtaqlar.BackColor = System.Drawing.Color.FromArgb(11, 79, 74);
            this.btnNavHesabatlar.BackColor = System.Drawing.Color.FromArgb(11, 79, 74);
            this.btnNavHaqqinda.BackColor = System.Drawing.Color.FromArgb(11, 79, 74);
            this.btnNavDashboard.Text = "İdarəetmə paneli";
            this.btnNavQeydiyyat.Text = "Qeydiyyat";
            this.btnNavQonaqlar.Text = "Qonaqlar";
            this.btnNavOtaqlar.Text = "Otaqlar";
            this.btnNavHesabatlar.Text = "Hesabatlar";
            this.btnNavHaqqinda.Text = "Haqqında";
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavQeydiyyat.Name = "btnNavQeydiyyat";
            this.btnNavQonaqlar.Name = "btnNavQonaqlar";
            this.btnNavOtaqlar.Name = "btnNavOtaqlar";
            this.btnNavHesabatlar.Name = "btnNavHesabatlar";
            this.btnNavHaqqinda.Name = "btnNavHaqqinda";

            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnNavDashboard.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 128);
            this.btnNavDashboard.Size = new System.Drawing.Size(216, 44);
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavDashboard.TabStop = false;

            this.btnNavQeydiyyat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavQeydiyyat.FlatAppearance.BorderSize = 0;
            this.btnNavQeydiyyat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnNavQeydiyyat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavQeydiyyat.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavQeydiyyat.ForeColor = System.Drawing.Color.White;
            this.btnNavQeydiyyat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavQeydiyyat.Location = new System.Drawing.Point(12, 180);
            this.btnNavQeydiyyat.Size = new System.Drawing.Size(216, 44);
            this.btnNavQeydiyyat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavQeydiyyat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavQeydiyyat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavQeydiyyat.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavQeydiyyat.TabStop = false;

            this.btnNavQonaqlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavQonaqlar.FlatAppearance.BorderSize = 0;
            this.btnNavQonaqlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnNavQonaqlar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavQonaqlar.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavQonaqlar.ForeColor = System.Drawing.Color.White;
            this.btnNavQonaqlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavQonaqlar.Location = new System.Drawing.Point(12, 232);
            this.btnNavQonaqlar.Size = new System.Drawing.Size(216, 44);
            this.btnNavQonaqlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavQonaqlar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavQonaqlar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavQonaqlar.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavQonaqlar.TabStop = false;

            this.btnNavOtaqlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavOtaqlar.FlatAppearance.BorderSize = 0;
            this.btnNavOtaqlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnNavOtaqlar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavOtaqlar.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavOtaqlar.ForeColor = System.Drawing.Color.White;
            this.btnNavOtaqlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOtaqlar.Location = new System.Drawing.Point(12, 284);
            this.btnNavOtaqlar.Size = new System.Drawing.Size(216, 44);
            this.btnNavOtaqlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavOtaqlar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavOtaqlar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavOtaqlar.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavOtaqlar.TabStop = false;

            this.btnNavHesabatlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHesabatlar.FlatAppearance.BorderSize = 0;
            this.btnNavHesabatlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnNavHesabatlar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavHesabatlar.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavHesabatlar.ForeColor = System.Drawing.Color.White;
            this.btnNavHesabatlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavHesabatlar.Location = new System.Drawing.Point(12, 336);
            this.btnNavHesabatlar.Size = new System.Drawing.Size(216, 44);
            this.btnNavHesabatlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHesabatlar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHesabatlar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavHesabatlar.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavHesabatlar.TabStop = false;

            this.btnNavHaqqinda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHaqqinda.FlatAppearance.BorderSize = 0;
            this.btnNavHaqqinda.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.btnNavHaqqinda.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnNavHaqqinda.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnNavHaqqinda.ForeColor = System.Drawing.Color.White;
            this.btnNavHaqqinda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavHaqqinda.Location = new System.Drawing.Point(12, 388);
            this.btnNavHaqqinda.Size = new System.Drawing.Size(216, 44);
            this.btnNavHaqqinda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHaqqinda.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHaqqinda.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNavHaqqinda.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavHaqqinda.TabStop = false;
            this.btnNavQeydiyyat.Click += new System.EventHandler(this.QeydiyyatAc);
            this.btnNavQonaqlar.Click += new System.EventHandler(this.QonaqlariAc);
            this.btnNavOtaqlar.Click += new System.EventHandler(this.OtaqlariAc);
            this.btnNavHesabatlar.Click += new System.EventHandler(this.HesabatlarAc);
            this.btnNavHaqqinda.Click += new System.EventHandler(this.HaqqindaAc);

            this.pnlSideLine2.BackColor = System.Drawing.Color.FromArgb(17, 94, 89);
            this.pnlSideLine2.Location = new System.Drawing.Point(18, 574);
            this.pnlSideLine2.Size = new System.Drawing.Size(204, 1);

            this.pnlSideInfo.BackColor = System.Drawing.Color.FromArgb(15, 95, 89);
            this.pnlSideInfo.Location = new System.Drawing.Point(16, 590);
            this.pnlSideInfo.Size = new System.Drawing.Size(208, 58);
            this.lblSideInfoTitle.AutoSize = true;
            this.lblSideInfoTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSideInfoTitle.ForeColor = System.Drawing.Color.White;
            this.lblSideInfoTitle.Location = new System.Drawing.Point(12, 8);
            this.lblSideInfoTitle.Text = "Qəbul";
            this.lblSideInfoText.AutoSize = true;
            this.lblSideInfoText.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSideInfoText.ForeColor = System.Drawing.Color.FromArgb(204, 251, 241);
            this.lblSideInfoText.Location = new System.Drawing.Point(12, 30);
            this.lblSideInfoText.Text = "24/7 açıqdır";
            this.pnlSideInfo.Controls.Add(this.lblSideInfoTitle);
            this.pnlSideInfo.Controls.Add(this.lblSideInfoText);

            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(153, 27, 27);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(12, 662);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(216, 42);
            this.btnLogout.Text = "Çıxış";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLogout.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.CixisEt);

            this.pnlSidebar.Controls.Add(this.picLogo);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblBrandSub);
            this.pnlSidebar.Controls.Add(this.pnlSideLine);
            this.pnlSidebar.Controls.Add(this.lblMenuCaption);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.btnNavQeydiyyat);
            this.pnlSidebar.Controls.Add(this.btnNavQonaqlar);
            this.pnlSidebar.Controls.Add(this.btnNavOtaqlar);
            this.pnlSidebar.Controls.Add(this.btnNavHesabatlar);
            this.pnlSidebar.Controls.Add(this.btnNavHaqqinda);
            this.pnlSidebar.Controls.Add(this.pnlSideLine2);
            this.pnlSidebar.Controls.Add(this.pnlSideInfo);
            this.pnlSidebar.Controls.Add(this.btnLogout);

            // ---------- MENU STRIP ----------
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(6, 2, 0, 2);
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Top;
            this.menuIdareetme.Text = "&İdarəetmə";
            this.menuQeydiyyat.Text = "Qeydiyyat";
            this.menuQeydiyyat.Click += new System.EventHandler(this.QeydiyyatAc);
            this.menuQonaqlar.Text = "Qonaqlar";
            this.menuQonaqlar.Click += new System.EventHandler(this.QonaqlariAc);
            this.menuOtaqlar.Text = "Otaqlar";
            this.menuOtaqlar.Click += new System.EventHandler(this.OtaqlariAc);
            this.menuHesabatlar.Text = "Hesabatlar";
            this.menuHesabatlar.Click += new System.EventHandler(this.HesabatlarAc);
            this.menuYenile.Text = "Paneli yenilə";
            this.menuYenile.Click += new System.EventHandler(this.MenuYenile_Click);
            this.menuIdareetme.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuQeydiyyat, this.menuQonaqlar, this.menuOtaqlar, this.menuHesabatlar, this.menuAyirici, this.menuYenile });
            this.menuAyarlar.Text = "&Parametrlər";
            this.menuDilFont.Text = "Dil və şrift...";
            this.menuDilFont.Click += new System.EventHandler(this.AyarlarAc);
            this.menuAyarlar.DropDownItems.Add(this.menuDilFont);
            this.menuKomek.Text = "&Kömək";
            this.menuHaqqinda.Text = "Haqqında";
            this.menuHaqqinda.Click += new System.EventHandler(this.HaqqindaAc);
            this.menuKomek.DropDownItems.Add(this.menuHaqqinda);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuIdareetme, this.menuAyarlar, this.menuKomek });

            // ---------- TOP PANEL ----------
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(240, 25);
            this.pnlTop.Size = new System.Drawing.Size(960, 64);

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPageTitle.Location = new System.Drawing.Point(26, 10);
            this.lblPageTitle.Text = "İdarəetmə Paneli";

            this.lblPageSub.AutoSize = true;
            this.lblPageSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPageSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPageSub.Location = new System.Drawing.Point(29, 40);
            this.lblPageSub.Text = "Otelin ümumi vəziyyəti";

            this.lblSaat.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSaat.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblSaat.Location = new System.Drawing.Point(822, 14);
            this.lblSaat.Size = new System.Drawing.Size(112, 26);
            this.lblSaat.Text = "00:00:00";
            this.lblSaat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblTarix.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTarix.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTarix.Location = new System.Drawing.Point(600, 20);
            this.lblTarix.Size = new System.Drawing.Size(216, 20);
            this.lblTarix.Text = "Tarix";
            this.lblTarix.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlTopLine.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlTopLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopLine.Height = 1;

            this.pnlTop.Controls.Add(this.lblPageTitle);
            this.pnlTop.Controls.Add(this.lblPageSub);
            this.pnlTop.Controls.Add(this.lblTarix);
            this.pnlTop.Controls.Add(this.lblSaat);
            this.pnlTop.Controls.Add(this.pnlTopLine);

            // ---------- STATUS STRIP ----------
            this.statusStrip1.BackColor = System.Drawing.Color.White;
            this.statusStrip1.SizingGrip = false;
            this.lblStatusSpring.Spring = true;
            this.lblStatusSpring.Text = "Hazırdır.";
            this.lblStatusSpring.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatusSpring.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStatusUser.Text = "İstifadəçi: admin";
            this.lblStatusUser.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStatusUser.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblStatusMuellif.Text = "Müəllif: Resul Kerimov";
            this.lblStatusMuellif.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStatusMuellif.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblStatusDate.Text = "";
            this.lblStatusDate.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStatusDate.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblStatusSpring, this.lblStatusUser, this.lblStatusMuellif, this.lblStatusDate });

            // ---------- CONTENT PANEL ----------
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;

            this.picBanner.BackColor = System.Drawing.Color.FromArgb(11, 79, 74);
            this.picBanner.Location = new System.Drawing.Point(24, 18);
            this.picBanner.Size = new System.Drawing.Size(912, 140);
            this.picBanner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBanner.TabStop = false;

            this.lblBannerTag.AutoSize = true;
            this.lblBannerTag.BackColor = System.Drawing.Color.Transparent;
            this.lblBannerTag.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBannerTag.ForeColor = System.Drawing.Color.FromArgb(153, 246, 228);
            this.lblBannerTag.Location = new System.Drawing.Point(28, 18);
            this.lblBannerTag.Text = "OTEL İDARƏETMƏ SİSTEMİ";

            this.lblBannerTitle.AutoSize = true;
            this.lblBannerTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBannerTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBannerTitle.ForeColor = System.Drawing.Color.White;
            this.lblBannerTitle.Location = new System.Drawing.Point(26, 40);
            this.lblBannerTitle.Text = "Xoş gəlmisiniz, Admin!";

            this.lblBannerSub.AutoSize = true;
            this.lblBannerSub.BackColor = System.Drawing.Color.Transparent;
            this.lblBannerSub.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblBannerSub.ForeColor = System.Drawing.Color.FromArgb(204, 251, 241);
            this.lblBannerSub.Location = new System.Drawing.Point(29, 86);
            this.lblBannerSub.Text = "Qonaq qeydiyyatı, otaq vəziyyəti və hesabatları buradan idarə edin.";

            this.picBanner.Controls.Add(this.lblBannerTag);
            this.picBanner.Controls.Add(this.lblBannerTitle);
            this.picBanner.Controls.Add(this.lblBannerSub);

            // Statistika kartları
            // 1-ci kart: Ümumi qonaqlar
            this.pnlCard1.BackColor = System.Drawing.Color.White;
            this.pnlCard1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard1.Location = new System.Drawing.Point(24, 172);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(214, 96);
            this.pnlCard1.Click += new System.EventHandler(this.QonaqlariAc);
            this.lblCard1Title.AutoSize = true;
            this.lblCard1Title.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCard1Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCard1Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCard1Title.Location = new System.Drawing.Point(14, 14);
            this.lblCard1Title.Name = "lblCard1Title";
            this.lblCard1Title.Text = "Ümumi qonaqlar";
            this.lblCard1Title.Click += new System.EventHandler(this.QonaqlariAc);
            this.lblStatQonaq.AutoSize = true;
            this.lblStatQonaq.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblStatQonaq.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblStatQonaq.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatQonaq.Location = new System.Drawing.Point(12, 34);
            this.lblStatQonaq.Name = "lblStatQonaq";
            this.lblStatQonaq.Text = "0";
            this.lblStatQonaq.Click += new System.EventHandler(this.QonaqlariAc);
            this.pnlCard1Icon.BackColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.pnlCard1Icon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard1Icon.Location = new System.Drawing.Point(158, 28);
            this.pnlCard1Icon.Name = "pnlCard1Icon";
            this.pnlCard1Icon.Size = new System.Drawing.Size(40, 40);
            this.pnlCard1Icon.Click += new System.EventHandler(this.QonaqlariAc);
            this.picCard1.BackColor = System.Drawing.Color.Transparent;
            this.picCard1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCard1.Name = "picCard1";
            this.picCard1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picCard1.TabStop = false;
            this.picCard1.Click += new System.EventHandler(this.QonaqlariAc);
            this.pnlCard1Icon.Controls.Add(this.picCard1);
            this.pnlCard1.Controls.Add(this.lblCard1Title);
            this.pnlCard1.Controls.Add(this.lblStatQonaq);
            this.pnlCard1.Controls.Add(this.pnlCard1Icon);

            // 2-ci kart: Boş otaqlar
            this.pnlCard2.BackColor = System.Drawing.Color.White;
            this.pnlCard2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard2.Location = new System.Drawing.Point(256, 172);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(214, 96);
            this.pnlCard2.Click += new System.EventHandler(this.OtaqlariAc);
            this.lblCard2Title.AutoSize = true;
            this.lblCard2Title.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCard2Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCard2Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCard2Title.Location = new System.Drawing.Point(14, 14);
            this.lblCard2Title.Name = "lblCard2Title";
            this.lblCard2Title.Text = "Boş otaqlar";
            this.lblCard2Title.Click += new System.EventHandler(this.OtaqlariAc);
            this.lblStatBos.AutoSize = true;
            this.lblStatBos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblStatBos.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblStatBos.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatBos.Location = new System.Drawing.Point(12, 34);
            this.lblStatBos.Name = "lblStatBos";
            this.lblStatBos.Text = "0";
            this.lblStatBos.Click += new System.EventHandler(this.OtaqlariAc);
            this.pnlCard2Icon.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlCard2Icon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard2Icon.Location = new System.Drawing.Point(158, 28);
            this.pnlCard2Icon.Name = "pnlCard2Icon";
            this.pnlCard2Icon.Size = new System.Drawing.Size(40, 40);
            this.pnlCard2Icon.Click += new System.EventHandler(this.OtaqlariAc);
            this.picCard2.BackColor = System.Drawing.Color.Transparent;
            this.picCard2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCard2.Name = "picCard2";
            this.picCard2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picCard2.TabStop = false;
            this.picCard2.Click += new System.EventHandler(this.OtaqlariAc);
            this.pnlCard2Icon.Controls.Add(this.picCard2);
            this.pnlCard2.Controls.Add(this.lblCard2Title);
            this.pnlCard2.Controls.Add(this.lblStatBos);
            this.pnlCard2.Controls.Add(this.pnlCard2Icon);

            // 3-cü kart: Dolu otaqlar
            this.pnlCard3.BackColor = System.Drawing.Color.White;
            this.pnlCard3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard3.Location = new System.Drawing.Point(488, 172);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(214, 96);
            this.pnlCard3.Click += new System.EventHandler(this.OtaqlariAc);
            this.lblCard3Title.AutoSize = true;
            this.lblCard3Title.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCard3Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCard3Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCard3Title.Location = new System.Drawing.Point(14, 14);
            this.lblCard3Title.Name = "lblCard3Title";
            this.lblCard3Title.Text = "Dolu otaqlar";
            this.lblCard3Title.Click += new System.EventHandler(this.OtaqlariAc);
            this.lblStatDolu.AutoSize = true;
            this.lblStatDolu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblStatDolu.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblStatDolu.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatDolu.Location = new System.Drawing.Point(12, 34);
            this.lblStatDolu.Name = "lblStatDolu";
            this.lblStatDolu.Text = "0";
            this.lblStatDolu.Click += new System.EventHandler(this.OtaqlariAc);
            this.pnlCard3Icon.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnlCard3Icon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard3Icon.Location = new System.Drawing.Point(158, 28);
            this.pnlCard3Icon.Name = "pnlCard3Icon";
            this.pnlCard3Icon.Size = new System.Drawing.Size(40, 40);
            this.pnlCard3Icon.Click += new System.EventHandler(this.OtaqlariAc);
            this.picCard3.BackColor = System.Drawing.Color.Transparent;
            this.picCard3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCard3.Name = "picCard3";
            this.picCard3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picCard3.TabStop = false;
            this.picCard3.Click += new System.EventHandler(this.OtaqlariAc);
            this.pnlCard3Icon.Controls.Add(this.picCard3);
            this.pnlCard3.Controls.Add(this.lblCard3Title);
            this.pnlCard3.Controls.Add(this.lblStatDolu);
            this.pnlCard3.Controls.Add(this.pnlCard3Icon);

            // 4-cü kart: Bu gün gələnlər
            this.pnlCard4.BackColor = System.Drawing.Color.White;
            this.pnlCard4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard4.Location = new System.Drawing.Point(720, 172);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(214, 96);
            this.pnlCard4.Click += new System.EventHandler(this.QeydiyyatAc);
            this.lblCard4Title.AutoSize = true;
            this.lblCard4Title.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCard4Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCard4Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCard4Title.Location = new System.Drawing.Point(14, 14);
            this.lblCard4Title.Name = "lblCard4Title";
            this.lblCard4Title.Text = "Bu gün gələnlər";
            this.lblCard4Title.Click += new System.EventHandler(this.QeydiyyatAc);
            this.lblStatBugun.AutoSize = true;
            this.lblStatBugun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblStatBugun.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblStatBugun.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatBugun.Location = new System.Drawing.Point(12, 34);
            this.lblStatBugun.Name = "lblStatBugun";
            this.lblStatBugun.Text = "0";
            this.lblStatBugun.Click += new System.EventHandler(this.QeydiyyatAc);
            this.pnlCard4Icon.BackColor = System.Drawing.Color.FromArgb(225, 29, 72);
            this.pnlCard4Icon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard4Icon.Location = new System.Drawing.Point(158, 28);
            this.pnlCard4Icon.Name = "pnlCard4Icon";
            this.pnlCard4Icon.Size = new System.Drawing.Size(40, 40);
            this.pnlCard4Icon.Click += new System.EventHandler(this.QeydiyyatAc);
            this.picCard4.BackColor = System.Drawing.Color.Transparent;
            this.picCard4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCard4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCard4.Name = "picCard4";
            this.picCard4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picCard4.TabStop = false;
            this.picCard4.Click += new System.EventHandler(this.QeydiyyatAc);
            this.pnlCard4Icon.Controls.Add(this.picCard4);
            this.pnlCard4.Controls.Add(this.lblCard4Title);
            this.pnlCard4.Controls.Add(this.lblStatBugun);
            this.pnlCard4.Controls.Add(this.pnlCard4Icon);

            this.lblSectionTitle.AutoSize = true;
            this.lblSectionTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSectionTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSectionTitle.Location = new System.Drawing.Point(24, 280);
            this.lblSectionTitle.Text = "Son qeydiyyatlar";

            this.colQonaq.HeaderText = "Qonaq";
            this.colQonaq.Name = "colQonaq";
            this.colQonaq.FillWeight = 120F;
            this.colQonaq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOtaq.HeaderText = "Otaq";
            this.colOtaq.Name = "colOtaq";
            this.colOtaq.FillWeight = 45F;
            this.colOtaq.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colGiris.HeaderText = "Giriş";
            this.colGiris.Name = "colGiris";
            this.colGiris.FillWeight = 70F;
            this.colGiris.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCixis.HeaderText = "Çıxış";
            this.colCixis.Name = "colCixis";
            this.colCixis.FillWeight = 70F;
            this.colCixis.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colGece.HeaderText = "Gecə";
            this.colGece.Name = "colGece";
            this.colGece.FillWeight = 40F;
            this.colGece.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMebleg.HeaderText = "Məbləğ";
            this.colMebleg.Name = "colMebleg";
            this.colMebleg.FillWeight = 75F;
            this.colMebleg.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.FillWeight = 80F;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.dgvSonQeydiyyatlar.Location = new System.Drawing.Point(24, 312);
            this.dgvSonQeydiyyatlar.Name = "dgvSonQeydiyyatlar";
            this.dgvSonQeydiyyatlar.Size = new System.Drawing.Size(912, 276);
            this.dgvSonQeydiyyatlar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colQonaq, this.colOtaq, this.colGiris, this.colCixis, this.colGece, this.colMebleg, this.colStatus });

            this.pnlContent.Controls.Add(this.picBanner);
            this.pnlContent.Controls.Add(this.pnlCard1);
            this.pnlContent.Controls.Add(this.pnlCard2);
            this.pnlContent.Controls.Add(this.pnlCard3);
            this.pnlContent.Controls.Add(this.pnlCard4);
            this.pnlContent.Controls.Add(this.lblSectionTitle);
            this.pnlContent.Controls.Add(this.dgvSonQeydiyyatlar);

            // ---------- TIMER ----------
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);

            // ---------- FORM ----------
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            // Docking sırası: əvvəl Fill, sonra Top/Bottom, ən sonda Left panel
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Otel Sistemi — İdarəetmə Paneli";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).EndInit();
            this.picBanner.ResumeLayout(false);
            this.picBanner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCard1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCard2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCard3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCard4)).EndInit();
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlCard1Icon.ResumeLayout(false);
            this.pnlCard2Icon.ResumeLayout(false);
            this.pnlCard3Icon.ResumeLayout(false);
            this.pnlCard4Icon.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar, pnlSideLine, pnlSideLine2, pnlSideInfo, pnlTop, pnlTopLine, pnlContent;
        private System.Windows.Forms.PictureBox picLogo, picBanner, picCard1, picCard2, picCard3, picCard4;
        private System.Windows.Forms.Label lblBrand, lblBrandSub, lblMenuCaption, lblSideInfoTitle, lblSideInfoText;
        private System.Windows.Forms.Button btnNavDashboard, btnNavQeydiyyat, btnNavQonaqlar, btnNavOtaqlar, btnNavHesabatlar, btnNavHaqqinda, btnLogout;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuIdareetme, menuQeydiyyat, menuQonaqlar, menuOtaqlar, menuHesabatlar, menuYenile, menuAyarlar, menuDilFont, menuKomek, menuHaqqinda;
        private System.Windows.Forms.ToolStripSeparator menuAyirici;
        private System.Windows.Forms.Label lblPageTitle, lblPageSub, lblTarix, lblSaat;
        private System.Windows.Forms.Label lblBannerTag, lblBannerTitle, lblBannerSub, lblSectionTitle;
        private System.Windows.Forms.Panel pnlCard1, pnlCard2, pnlCard3, pnlCard4, pnlCard1Icon, pnlCard2Icon, pnlCard3Icon, pnlCard4Icon;
        private System.Windows.Forms.Label lblCard1Title, lblCard2Title, lblCard3Title, lblCard4Title, lblStatQonaq, lblStatBos, lblStatDolu, lblStatBugun;
        private System.Windows.Forms.DataGridView dgvSonQeydiyyatlar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQonaq, colOtaq, colGiris, colCixis, colGece, colMebleg, colStatus;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusSpring, lblStatusUser, lblStatusMuellif, lblStatusDate;
        private System.Windows.Forms.Timer timerClock;
    }
}
