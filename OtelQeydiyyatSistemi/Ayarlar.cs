using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>
    /// Proqram parametrləri: dil (az/en/ru) və şrift ailəsi.
    /// Data\ayarlar.txt faylında saxlanılır.
    /// </summary>
    public static class Ayarlar
    {
        public static string DilKodu = "az";
        public static string FontAdi = "Segoe UI";

        public static string Fayl
        {
            get { return Path.Combine(Veriler.DataQovluq, "ayarlar.txt"); }
        }

        public static void Yukle()
        {
            try
            {
                if (File.Exists(Fayl))
                {
                    foreach (string setir in File.ReadAllLines(Fayl, Encoding.UTF8))
                    {
                        int idx = setir.IndexOf('=');
                        if (idx <= 0) continue;

                        string acar = setir.Substring(0, idx).Trim().ToLowerInvariant();
                        string deyer = setir.Substring(idx + 1).Trim();

                        if (acar == "dil" && (deyer == "az" || deyer == "en" || deyer == "ru"))
                            DilKodu = deyer;
                        else if (acar == "font" && !string.IsNullOrWhiteSpace(deyer))
                            FontAdi = deyer;
                    }
                }
            }
            catch
            {
                // zədələnmiş parametr faylı proqramın işinə mane olmur
            }

            Dil.Cari = DilKodu;
            if (string.IsNullOrWhiteSpace(FontAdi)) FontAdi = "Segoe UI";
        }

        public static void Saxla()
        {
            try
            {
                Directory.CreateDirectory(Veriler.DataQovluq);
                File.WriteAllLines(Fayl, new[]
                {
                    "dil=" + DilKodu,
                    "font=" + FontAdi
                }, new UTF8Encoding(false));
            }
            catch
            {
                // parametrlər yazıla bilməsə də proqram işləməyə davam edir
            }
        }

        /// <summary>Formaya həm dili, həm də şrifti tətbiq edir.</summary>
        public static void FormuTetbiq(Form forma)
        {
            if (forma == null) return;
            Dil.TetbiqEt(forma);
            FontTetbiq(forma);
        }

        public static Font CariFont(float olcu, FontStyle stil = FontStyle.Regular)
        {
            try
            {
                return new Font(FontAdi, olcu, stil);
            }
            catch
            {
                return new Font("Segoe UI", olcu, stil);
            }
        }

        public static Font FontCevir(Font f)
        {
            if (f == null) return null;
            try
            {
                if (string.Equals(f.Name, FontAdi, StringComparison.OrdinalIgnoreCase)) return f;
                return new Font(FontAdi, f.Size, f.Style, f.Unit, f.GdiCharSet);
            }
            catch
            {
                return f;
            }
        }

        /// <summary>Bütün idarəetmə elementlərinə seçilmiş şrift ailəsini tətbiq edir (ölçü və stil saxlanılır).</summary>
        public static void FontTetbiq(Control kok)
        {
            if (kok == null || string.IsNullOrWhiteSpace(FontAdi)) return;

            try
            {
                if (kok is Form) kok.Font = FontCevir(kok.Font);
            }
            catch { }

            if (kok is ToolStrip)
            {
                FontStrip((ToolStrip)kok);
                return;
            }

            if (kok is DataGridView)
            {
                FontGrid((DataGridView)kok);
                return;
            }

            foreach (Control c in kok.Controls)
            {
                try
                {
                    if (c is ToolStrip)
                    {
                        FontStrip((ToolStrip)c);
                        continue;
                    }
                    if (c is DataGridView)
                    {
                        FontGrid((DataGridView)c);
                        continue;
                    }
                    c.Font = FontCevir(c.Font);
                }
                catch { }

                if (c.Controls.Count > 0) FontTetbiq(c);
            }
        }

        private static void FontStrip(ToolStrip ts)
        {
            try { ts.Font = FontCevir(ts.Font); } catch { }
            foreach (ToolStripItem it in ts.Items) FontItem(it);
        }

        private static void FontItem(ToolStripItem it)
        {
            try { it.Font = FontCevir(it.Font); } catch { }
            var acilan = it as ToolStripDropDownItem;
            if (acilan != null)
            {
                foreach (ToolStripItem alt in acilan.DropDownItems) FontItem(alt);
            }
        }

        private static void FontGrid(DataGridView g)
        {
            try
            {
                g.Font = FontCevir(g.Font);
                g.DefaultCellStyle.Font = FontCevir(g.DefaultCellStyle.Font);
                g.ColumnHeadersDefaultCellStyle.Font = FontCevir(g.ColumnHeadersDefaultCellStyle.Font);
                if (g.AlternatingRowsDefaultCellStyle.Font != null)
                    g.AlternatingRowsDefaultCellStyle.Font = FontCevir(g.AlternatingRowsDefaultCellStyle.Font);

                foreach (DataGridViewColumn col in g.Columns)
                {
                    if (col.DefaultCellStyle.Font != null)
                        col.DefaultCellStyle.Font = FontCevir(col.DefaultCellStyle.Font);
                    if (col.HeaderCell.Style.Font != null)
                        col.HeaderCell.Style.Font = FontCevir(col.HeaderCell.Style.Font);
                }
            }
            catch { }
        }
    }
}
