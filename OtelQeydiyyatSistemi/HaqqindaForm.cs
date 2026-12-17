using System;
using System.Drawing;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>
    /// "Haqqında" formu: RichTextBox, TrackBar, ColorDialog və FontDialog.
    /// </summary>
    public partial class HaqqindaForm : Form
    {
        public HaqqindaForm()
        {
            InitializeComponent();
        }

        private void HaqqindaForm_Load(object sender, EventArgs e)
        {
            picLogo.Image = Theme.Sekil("logo.png");

            Theme.Dugme(btnReng, Theme.Primary);
            Theme.Dugme(btnSrift, Theme.Info);
            Theme.Dugme(btnBagla, Theme.PrimaryDark);

            Ayarlar.FormuTetbiq(this);

            BilgiYaz();
            trkZoom.Value = 10;
            rtbInfo.ZoomFactor = 1.0f;
            lblZoomDeyer.Text = "100%";
        }

        private void BilgiYaz()
        {
            rtbInfo.Clear();

            void Basliq(string metn)
            {
                rtbInfo.SelectionFont = Ayarlar.CariFont(11F, FontStyle.Bold);
                rtbInfo.SelectionColor = Theme.PrimaryDark;
                rtbInfo.AppendText(metn + "\n");
            }

            void Metn(string metn)
            {
                rtbInfo.SelectionFont = Ayarlar.CariFont(10F, FontStyle.Regular);
                rtbInfo.SelectionColor = Theme.TextDark;
                rtbInfo.AppendText(metn + "\n");
            }

            rtbInfo.SelectionFont = Ayarlar.CariFont(15F, FontStyle.Bold);
            rtbInfo.SelectionColor = Theme.TextDark;
            rtbInfo.AppendText(Dil.T("Otel İdarəetmə Sistemi") + "\n");
            rtbInfo.SelectionFont = Ayarlar.CariFont(9.5F, FontStyle.Italic);
            rtbInfo.SelectionColor = Theme.TextMuted;
            rtbInfo.AppendText(Dil.T("Müasir proqramlaşdırma dilləri I (KOMP 359) — sərbəst iş layihəsi") + "\n\n");

            Basliq(Dil.T("Layihənin məqsədi"));
            Metn(Dil.T("C# Windows Forms mühitində otel üçün qonaq, otaq və qeydiyyat idarəetmə sisteminin hazırlanması.") + "\n");

            Basliq(Dil.T("Əsas imkanlar"));
            Metn(Dil.T("• Giriş ekranı: istifadəçi adı və şifrənin yoxlanması, ErrorProvider ilə xəta göstərilməsi"));
            Metn(Dil.T("• İdarəetmə paneli: statistika kartları, canlı saat və son qeydiyyatlar cədvəli"));
            Metn(Dil.T("• Qeydiyyat: qonaq məlumatlarının daxil edilməsi, FİN nömrəsi (7 simvol, böyük hərf/rəqəm), otaq seçimi, gecə sayına görə qiymətin avtomatik hesablanması"));
            Metn(Dil.T("• Qonaqlar: axtarış, status üzrə süzgəc, erkən çıxış və silmə"));
            Metn(Dil.T("• Otaqlar: otaqların xəritəsi, boş/dolu vəziyyətinə görə rəngləmə, otağa birbaşa qeydiyyat"));
            Metn(Dil.T("• Hesabatlar: tarix aralığına görə süzgəc, statistik göstəricilər, diaqram, TXT ixracı və çap"));
            Metn(Dil.T("• Ödəniş sistemi: nağd/kart, ödənilmiş məbləğ, qalan borc və qəbz"));
            Metn(Dil.T("• Dil və şrift: Azərbaycan, English, Русский; şriftin dəyişdirilməsi"));
            Metn(Dil.T("• Bütün məlumatlar Data qovluğundakı qonaqlar.txt faylında saxlanılır") + "\n");

            Basliq(Dil.T("Qiymət qaydaları"));
            Metn(Dil.T("Standart — 60 AZN (101, 102), Lüks — 120 AZN (103, 104, 105, 109, 110), Ailə — 150 AZN (106, 107, 111)."));
            Metn(Dil.T("Səhər yeməyi 10 AZN/gecə, gecə yeməyi 15 AZN/gecə, Wi-Fi 5 AZN/gecə."));
            Metn(Dil.T("3–7 gecə üçün 5%, 7 gecədən çox qalma üçün 10% endirim tətbiq olunur.") + "\n");

            Basliq(Dil.T("İstifadə olunan WinForms alətləri"));
            Metn(Dil.T("Form, Panel, Label, TextBox, RichTextBox, ComboBox, CheckBox, NumericUpDown, DateTimePicker, PictureBox, TrackBar, Button, DataGridView, MenuStrip, StatusStrip, Timer, ErrorProvider, ColorDialog, FontDialog, SaveFileDialog, PrintDocument, PrintPreviewDialog, MessageBox.") + "\n");

            Basliq(Dil.T("Müəllif"));
            Metn(Dil.T("Hazırladı: Resul Kerimov"));
            Metn(Dil.T("Telefon: 070-827-79-16"));
            Metn(Dil.T("E-poçt: rkerimov16@std.beu.edu.az"));

            rtbInfo.SelectionStart = 0;
            rtbInfo.SelectionLength = 0;
        }

        private void trkZoom_Scroll(object sender, EventArgs e)
        {
            // ZoomFactor mətni formatını itirmədən böyüdür/kiçildir (8 → 80%, 20 → 200%)
            rtbInfo.ZoomFactor = trkZoom.Value / 10f;
            lblZoomDeyer.Text = (trkZoom.Value * 10) + "%";
        }

        private void btnReng_Click(object sender, EventArgs e)
        {
            using (var cd = new ColorDialog())
            {
                cd.Color = rtbInfo.ForeColor;
                cd.FullOpen = true;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    rtbInfo.ForeColor = cd.Color;
                }
            }
        }

        private void btnSrift_Click(object sender, EventArgs e)
        {
            using (var fd = new FontDialog())
            {
                fd.Font = rtbInfo.SelectionFont ?? rtbInfo.Font;
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    if (rtbInfo.SelectionLength > 0)
                        rtbInfo.SelectionFont = fd.Font;
                    else
                        rtbInfo.Font = fd.Font;
                }
            }
        }

        private void btnBagla_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
