using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>
    /// Proqramın rəngləri və vizual köməkçi metodları.
    /// Xəstəxana sistemindəki dizaynın eyni rəng palitrası saxlanılıb.
    /// </summary>
    public static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(13, 148, 136);       // tünd firuzəyi (əsas)
        public static readonly Color PrimaryDark = Color.FromArgb(15, 118, 110);
        public static readonly Color SidebarBg = Color.FromArgb(11, 79, 74);
        public static readonly Color SidebarHover = Color.FromArgb(17, 94, 89);
        public static readonly Color SidebarActive = Color.FromArgb(15, 118, 110);
        public static readonly Color Bg = Color.FromArgb(241, 245, 249);
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Info = Color.FromArgb(37, 99, 235);
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color SoftTeal = Color.FromArgb(204, 251, 241);
        public static readonly Color SoftRed = Color.FromArgb(254, 226, 226);
        public static readonly Color SoftAmber = Color.FromArgb(254, 243, 199);

        /// <summary>Şəkillərin yerləşdiyi qovluq (exe-nin yanındakı Images qovluğu).</summary>
        public static string ImagesQovluq
        {
            get { return Path.Combine(AppContext.BaseDirectory, "Images"); }
        }

        /// <summary>Images qovluğundan şəkil oxuyur, tapılmasa null qaytarır (proqram çökmür).</summary>
        public static Image Sekil(string ad, int olcu = 0)
        {
            try
            {
                Image xam = SekilYukle(Path.Combine(ImagesQovluq, ad));
                if (xam == null) return null;
                if (olcu <= 0) return xam;

                var bmp = new Bitmap(olcu, olcu);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.DrawImage(xam, 0, 0, olcu, olcu);
                }
                xam.Dispose();
                return bmp;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Faylı kilidləmədən şəkil oxuyur (fayl sonradan dəyişdirilə bilər).</summary>
        public static Image SekilYukle(string tamYol)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tamYol) || !File.Exists(tamYol)) return null;
                using (var fs = new FileStream(tamYol, FileMode.Open, FileAccess.Read))
                using (var img = Image.FromStream(fs))
                {
                    return new Bitmap(img);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Rəngi qədər tündləşdirir (hover effektləri üçün).</summary>
        public static Color Tundlas(Color c, double faiz)
        {
            return Color.FromArgb(
                Math.Max(0, (int)(c.R * (1 - faiz))),
                Math.Max(0, (int)(c.G * (1 - faiz))),
                Math.Max(0, (int)(c.B * (1 - faiz))));
        }

        /// <summary>Düyməni müasir düz (flat) görkəmə salır.</summary>
        public static void Dugme(Button b, Color arxa, Color? yaz = null)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = arxa;
            b.ForeColor = yaz ?? Color.White;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            b.FlatAppearance.MouseOverBackColor = Tundlas(arxa, 0.12);
            b.FlatAppearance.MouseDownBackColor = Tundlas(arxa, 0.22);
            b.UseVisualStyleBackColor = false;
        }

        /// <summary>DataGridView-ə vahid, səliqəli görkəm verir.</summary>
        public static void GridStill(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.AllowUserToResizeColumns = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.RowTemplate.Height = 36;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(226, 232, 240);

            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            g.ColumnHeadersDefaultCellStyle.ForeColor = TextDark;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextDark;

            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            g.DefaultCellStyle.ForeColor = TextDark;
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
            g.DefaultCellStyle.SelectionForeColor = TextDark;

            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextDark;
        }

        /// <summary>Status mətninə uyğun rəng qaytarır.</summary>
        public static Color StatusRengi(string status)
        {
            if (status == "Aktiv") return Success;
            if (status == "Gözləyir") return Warning;
            return TextMuted;
        }
    }
}
