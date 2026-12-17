using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Media;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>
    /// Qonaq qeydiyyatı formu: əlavə etmə, redaktə, silmə, axtarış,
    /// boş otaq seçimi və canlı qiymət hesabı.
    /// </summary>
    public partial class QeydiyyatForm : Form
    {
        private int? secilenId = null;      // cədvəldə seçilmiş qonağın ID-si
        private bool yuklenir = false;      // hadisələrin müvəqqəti susdurulması
        private string ilkinOtaq = null;    // Otaqlar formundan açılıbsa seçiləcək otaq
        private bool telFormatlanir = false; // Telefon mətninin proqram tərəfindən formatlanması
        private bool finYazilir = false;     // FİN sahəsinin proqram tərəfindən təmizlənməsi
        private decimal cariMebleg = 0m;     // Hazırda hesablanmış ümumi məbləğ

        // Telefon nömrəsi üçün yeganə düzgün format: 0XX-XXX-XX-XX
        private const string TelefonFormati = "0XX-XXX-XX-XX";

        // FİN nömrəsi: 7 simvol — yalnız böyük latın hərfləri (A-Z) və rəqəmlər
        private const int FinUzunluq = 7;
        private static readonly Regex FinFormati = new Regex("^[A-Z0-9]{7}$", RegexOptions.Compiled);

        public QeydiyyatForm()
        {
            InitializeComponent();
        }

        public QeydiyyatForm(string ilkinOtaq) : this()
        {
            this.ilkinOtaq = ilkinOtaq;
        }

        private void QeydiyyatForm_Load(object sender, EventArgs e)
        {
            Theme.GridStill(dgvQonaqlar);
            Theme.Dugme(btnQeydiyyat, Theme.Primary);
            Theme.Dugme(btnYenile, Theme.Info);
            Theme.Dugme(btnSil, Theme.Danger);
            Theme.Dugme(btnTemizle, Color.FromArgb(100, 116, 139));

            cmbOdenis.Items.Clear();
            cmbOdenis.Items.Add(Dil.T("Nağd"));
            cmbOdenis.Items.Add(Dil.T("Kart"));
            cmbOdenis.SelectedIndex = 0;

            Ayarlar.FormuTetbiq(this);
            GridDoldur();
            FormuTemizle();

            if (!string.IsNullOrEmpty(ilkinOtaq))
            {
                OtaqlariYenile(ilkinOtaq);
            }
        }

        // ===================== CƏDVƏL =====================
        private void GridDoldur(string axtar = "")
        {
            yuklenir = true;
            dgvQonaqlar.Rows.Clear();
            int say = 0;

            foreach (Qonaq q in Veriler.Qonaqlar)
            {
                string menbe = string.Join(" ", new string[]
                {
                    q.Ad, q.Soyad, q.Telefon, q.OtaqNo, q.OtaqTipi, q.FinNomresi, q.Email, q.Status
                });

                if (!IcindeVar(menbe, axtar)) continue;

                int indeks = dgvQonaqlar.Rows.Add(
                    q.Id,
                    q.TamAd,
                    q.FinNomresi,
                    q.OtaqNo,
                    Dil.OtaqTipi(q.OtaqTipi),
                    q.Giris.ToString("dd.MM.yyyy"),
                    q.Cixis.ToString("dd.MM.yyyy"),
                    q.Gece,
                    q.Mebleg.ToString("0.00"),
                    Dil.Status(q.Status));

                DataGridViewCell statusHucre = dgvQonaqlar.Rows[indeks].Cells["colStatus"];
                statusHucre.Style.ForeColor = Theme.StatusRengi(q.Status);
                statusHucre.Style.Font = Ayarlar.CariFont(9F, FontStyle.Bold);

                say++;
            }

            dgvQonaqlar.ClearSelection();
            lblSay.Text = (string.IsNullOrWhiteSpace(axtar) ? Dil.T("Ümumi:") : Dil.T("Tapıldı:"))
                + " " + say + " " + Dil.T("qeydiyyat");
            lblGelir.Text = Dil.T("Ümumi gəlir:") + " " + Veriler.Qonaqlar.Sum(q => q.Mebleg).ToString("0.00") + " AZN";
            yuklenir = false;
        }

        private static bool IcindeVar(string menbe, string axtar)
        {
            if (string.IsNullOrWhiteSpace(axtar)) return true;
            CompareInfo ci = CultureInfo.GetCultureInfo("az-Latn-AZ").CompareInfo;
            return ci.IndexOf(menbe ?? "", axtar, CompareOptions.IgnoreCase) >= 0;
        }

        private void SetiriSec(int id)
        {
            foreach (DataGridViewRow row in dgvQonaqlar.Rows)
            {
                if (Convert.ToInt32(row.Cells["colId"].Value) == id)
                {
                    row.Selected = true;
                    break;
                }
            }
        }

        private void txtAxtar_TextChanged(object sender, EventArgs e)
        {
            GridDoldur(txtAxtar.Text);
        }

        private void dgvQonaqlar_SelectionChanged(object sender, EventArgs e)
        {
            if (yuklenir) return;
            if (dgvQonaqlar.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvQonaqlar.SelectedRows[0];
            if (row.Cells["colId"].Value == null) return;

            int id = Convert.ToInt32(row.Cells["colId"].Value);
            Qonaq q = Veriler.QonaqTap(id);
            if (q == null) return;

            SeciliYukle(q);
        }

        private void SeciliYukle(Qonaq q)
        {
            yuklenir = true;
            secilenId = q.Id;
            txtAd.Text = q.Ad;
            txtSoyad.Text = q.Soyad;
            txtTelefon.Text = q.Telefon;
            txtEmail.Text = q.Email;
            txtFin.Text = q.FinNomresi;
            dtpGiris.Value = q.Giris;
            dtpCixis.Value = q.Cixis;
            numQonaq.Value = Math.Max(numQonaq.Minimum, Math.Min(numQonaq.Maximum, q.QonaqSayi));
            chkSeher.Checked = q.SeherYemeyi;
            chkGece.Checked = q.GeceYemeyi;
            chkWiFi.Checked = q.WiFi;
            rtbQeyd.Text = q.Qeyd;
            cmbOdenis.SelectedIndex = q.OdenisUsulu == "Kart" ? 1 : 0;
            numOdenilmis.Value = Math.Max(numOdenilmis.Minimum, Math.Min(numOdenilmis.Maximum, q.Odenilmis));
            errorProvider1.Clear();
            lblSecim.Text = Dil.T("Seçilmiş qonaq:") + " #" + q.Id + "  " + q.TamAd + "  (" + Dil.T("otaq") + " " + q.OtaqNo + ")";
            lblMesaj.Text = "";
            yuklenir = false;

            // Otaq siyahısı seçilmiş qonağın öz otağını da əhatə etməlidir
            OtaqlariYenile(q.OtaqNo);
        }

        private void FormuTemizle()
        {
            yuklenir = true;
            secilenId = null;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            txtFin.Clear();
            dtpGiris.Value = DateTime.Today;
            dtpCixis.Value = DateTime.Today.AddDays(1);
            numQonaq.Value = 1;
            chkSeher.Checked = false;
            chkGece.Checked = false;
            chkWiFi.Checked = false;
            rtbQeyd.Clear();
            cmbOdenis.SelectedIndex = 0;
            numOdenilmis.Value = 0m;
            cmbOtaq.Items.Clear();
            cmbOtaq.SelectedIndex = -1;
            errorProvider1.Clear();
            lblSecim.Text = Dil.T("Seçilmiş qonaq: yoxdur");
            dgvQonaqlar.ClearSelection();
            lblMesaj.Text = "";
            yuklenir = false;

            OtaqlariYenile();
        }

        private void Mesaj(string metn, bool xeta)
        {
            lblMesaj.ForeColor = xeta ? Theme.Danger : Theme.Success;
            lblMesaj.Text = metn;
        }

        // ===================== OTAQ VƏ QİYMƏT =====================
        /// <summary>Seçilmiş tarixlər üçün boş otaqları ComboBox-a doldurur.</summary>
        private void OtaqlariYenile(string secilecekOtaq = null)
        {
            string kohne = secilecekOtaq;
            if (kohne == null)
            {
                Otaq secili = cmbOtaq.SelectedItem as Otaq;
                if (secili != null) kohne = secili.Nomre;
            }

            yuklenir = true;
            cmbOtaq.Items.Clear();

            int secIndex = -1;
            var boslar = Veriler.BosOtaqlar(dtpGiris.Value.Date, dtpCixis.Value.Date, secilenId);
            foreach (var o in boslar)
            {
                int idx = cmbOtaq.Items.Add(o);
                if (o.Nomre == kohne) secIndex = idx;
            }

            if (secIndex >= 0) cmbOtaq.SelectedIndex = secIndex;
            else cmbOtaq.SelectedIndex = -1;

            yuklenir = false;
            MeblegYenile();
        }

        /// <summary>Seçilmiş otaq, tarix və xidmətlərə görə məbləği yeniləyir.</summary>
        private void MeblegYenile()
        {
            Otaq otaq = cmbOtaq.SelectedItem as Otaq;

            if (otaq == null)
            {
                cariMebleg = 0m;
                lblMebleg.Text = Dil.T("Məbləğ:") + " 0.00 AZN";
                lblMeblegDetal.Text = cmbOtaq.Items.Count == 0
                    ? Dil.T("Bu tarixlər üçün boş otaq yoxdur.")
                    : Dil.T("Otaq seçin və tarixləri qeyd edin.");
                OdenisYenile();
                return;
            }

            int gece;
            decimal otaqCem, xidmetCem, endirim;
            decimal yekun = Veriler.QiymetHesabla(
                otaq.Nomre,
                dtpGiris.Value.Date,
                dtpCixis.Value.Date,
                chkSeher.Checked,
                chkGece.Checked,
                chkWiFi.Checked,
                out gece, out otaqCem, out xidmetCem, out endirim);

            if (gece <= 0)
            {
                cariMebleg = 0m;
                lblMebleg.Text = Dil.T("Məbləğ:") + " 0.00 AZN";
                lblMeblegDetal.Text = Dil.T("Çıxış tarixi giriş tarixindən sonra olmalıdır.");
                OdenisYenile();
                return;
            }

            cariMebleg = yekun;
            lblMebleg.Text = Dil.T("Məbləğ:") + " " + yekun.ToString("0.00") + " AZN";

            string detal = gece + " " + Dil.T("gecə") + " × " + otaq.Qiymet.ToString("0") + " AZN";
            if (xidmetCem > 0) detal += " + " + Dil.T("xidmətlər") + " " + xidmetCem.ToString("0.00");
            if (endirim > 0) detal += " − " + Dil.T("endirim") + " " + endirim.ToString("0.00");
            detal += " = " + yekun.ToString("0.00") + " AZN";
            lblMeblegDetal.Text = detal;

            OdenisYenile();
        }

        private void OdenisYenile()
        {
            decimal qaliq = Math.Max(0m, cariMebleg - numOdenilmis.Value);
            lblQaliq.Text = Dil.T("Qalan borc:") + " " + qaliq.ToString("0.00") + " AZN";
            lblQaliq.ForeColor = qaliq > 0 ? Theme.Danger : Theme.Success;
        }

        private void OdenisDeyisdi(object sender, EventArgs e)
        {
            OdenisYenile();
        }

        private void dtpGiris_ValueChanged(object sender, EventArgs e)
        {
            if (yuklenir) return;
            OtaqlariYenile();
        }

        private void dtpCixis_ValueChanged(object sender, EventArgs e)
        {
            if (yuklenir) return;
            OtaqlariYenile();
        }

        private void cmbOtaq_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yuklenir) return;
            MeblegYenile();
        }

        private void XidmetDeyisdi(object sender, EventArgs e)
        {
            if (yuklenir) return;
            MeblegYenile();
        }

        // ===================== YOXLAMA (ErrorProvider) =====================
        private bool FormuYoxla()
        {
            errorProvider1.Clear();
            bool dogru = true;

            if (txtAd.Text.Trim().Length < 2)
            {
                errorProvider1.SetError(txtAd, Dil.T("Ad ən azı 2 hərf olmalıdır."));
                dogru = false;
            }
            if (txtSoyad.Text.Trim().Length < 2)
            {
                errorProvider1.SetError(txtSoyad, Dil.T("Soyad ən azı 2 hərf olmalıdır."));
                dogru = false;
            }

            string tel = txtTelefon.Text.Trim();
            if (tel.Length == 0)
            {
                errorProvider1.SetError(txtTelefon, Dil.T("Telefon nömrəsi boş ola bilməz."));
                dogru = false;
            }
            else if (!TelefonDuzgundur(tel))
            {
                errorProvider1.SetError(txtTelefon, Dil.T("Telefon yalnız rəqəmlərdən ibarət olmalıdır. Format: 0XX-XXX-XX-XX"));
                dogru = false;
            }

            string email = txtEmail.Text.Trim();
            if (email.Length > 0 && !EmailDuzgundur(email))
            {
                errorProvider1.SetError(txtEmail, Dil.T("E-poçt ünvanı yanlışdır. Məs: ad@mail.com"));
                dogru = false;
            }

            string fin = txtFin.Text.Trim();
            if (fin.Length > 0 && !FinDuzgundur(fin))
            {
                errorProvider1.SetError(txtFin, Dil.T("FİN nömrəsi 7 simvol olmalıdır: yalnız böyük latın hərfləri və rəqəmlər. Məs: 5AB1CD2"));
                dogru = false;
            }

            if (secilenId == null && dtpGiris.Value.Date < DateTime.Today)
            {
                errorProvider1.SetError(dtpGiris, Dil.T("Giriş tarixi bu gündən əvvəl ola bilməz."));
                dogru = false;
            }
            if (dtpCixis.Value.Date <= dtpGiris.Value.Date)
            {
                errorProvider1.SetError(dtpCixis, Dil.T("Çıxış tarixi giriş tarixindən sonra olmalıdır."));
                dogru = false;
            }

            Otaq otaq = cmbOtaq.SelectedItem as Otaq;
            if (otaq == null)
            {
                errorProvider1.SetError(cmbOtaq, Dil.T("Boş otaq seçin."));
                dogru = false;
            }
            else
            {
                if ((int)numQonaq.Value > otaq.Tutum)
                {
                    errorProvider1.SetError(numQonaq, string.Format(Dil.T("Bu otağın tutumu {0} nəfərdir."), otaq.Tutum));
                    dogru = false;
                }
                if (Veriler.OtaqTutulub(otaq.Nomre, dtpGiris.Value.Date, dtpCixis.Value.Date, secilenId))
                {
                    errorProvider1.SetError(cmbOtaq, Dil.T("Bu otaq seçilmiş tarixlərdə doludur."));
                    dogru = false;
                }
            }

            if (numOdenilmis.Value > cariMebleg && cariMebleg > 0m)
            {
                errorProvider1.SetError(numOdenilmis, Dil.T("Ödənilmiş məbləğ ümumi məbləğdən çox ola bilməz."));
                dogru = false;
            }

            return dogru;
        }

        // ---------- TELEFON: yalnız rəqəm, avtomatik format 0XX-XXX-XX-XX ----------
        private void txtTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Hərflər və digər simvollar daxil edilə bilməz — yalnız rəqəmlər
            // və idarəetmə düymələri (Backspace, Delete, oxlar və s.) keçir.
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private static string TelefonReqemleri(string tel)
        {
            string reqemler = new string((tel ?? "").Where(char.IsDigit).ToArray());

            // Köhnə format (+994 XX XXX XX XX) ilə yazılmış nömrələri yerli formata çevirir
            if (reqemler.Length == 12 && reqemler.StartsWith("994"))
                reqemler = "0" + reqemler.Substring(3);

            if (reqemler.Length > 10) reqemler = reqemler.Substring(0, 10);
            return reqemler;
        }

        private static string FormatTelefon(string reqemler)
        {
            if (reqemler.Length <= 3) return reqemler;
            if (reqemler.Length <= 6) return reqemler.Substring(0, 3) + "-" + reqemler.Substring(3);
            if (reqemler.Length <= 8) return reqemler.Substring(0, 3) + "-" + reqemler.Substring(3, 3) + "-" + reqemler.Substring(6);
            return reqemler.Substring(0, 3) + "-" + reqemler.Substring(3, 3) + "-" + reqemler.Substring(6, 2) + "-" + reqemler.Substring(8);
        }

        private void txtTelefon_TextChanged(object sender, EventArgs e)
        {
            if (telFormatlanir) return;

            string formatli = FormatTelefon(TelefonReqemleri(txtTelefon.Text));
            if (formatli == txtTelefon.Text) return;

            telFormatlanir = true;
            txtTelefon.Text = formatli;
            txtTelefon.SelectionStart = txtTelefon.Text.Length;
            telFormatlanir = false;
        }

        private void txtTelefon_Leave(object sender, EventArgs e)
        {
            string tel = txtTelefon.Text.Trim();
            if (tel.Length == 0)
                errorProvider1.SetError(txtTelefon, Dil.T("Telefon nömrəsi boş ola bilməz."));
            else if (!TelefonDuzgundur(tel))
                errorProvider1.SetError(txtTelefon, Dil.T("Telefon yalnız rəqəmlərdən ibarət olmalıdır. Format: 0XX-XXX-XX-XX"));
            else
                errorProvider1.SetError(txtTelefon, "");
        }

        private static bool TelefonDuzgundur(string tel)
        {
            if (string.IsNullOrEmpty(tel)) return false;

            string reqemler = new string(tel.Where(char.IsDigit).ToArray());
            if (reqemler.Length != 10) return false;
            if (reqemler[0] != '0') return false;                    // nömrə 0 ilə başlamalıdır
            if (tel != FormatTelefon(reqemler)) return false;        // yalnız rəqəm və tire, düzgün yerlərdə
            return true;
        }

        // ---------- E-POÇT: ad@domen.uzantı formatı ----------
        private static readonly Regex EmailFormati = new Regex(
            @"^[A-Za-z0-9](?:[A-Za-z0-9._%+\-]*[A-Za-z0-9])?@(?:[A-Za-z0-9](?:[A-Za-z0-9\-]*[A-Za-z0-9])?\.)+[A-Za-z]{2,}$",
            RegexOptions.Compiled);

        private static bool EmailDuzgundur(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            email = email.Trim();

            if (email.Length > 80) return false;
            if (email.Contains("..")) return false;                  // iki nöqtə ardıcıl ola bilməz
            if (!EmailFormati.IsMatch(email)) return false;

            string yerliHisse = email.Substring(0, email.IndexOf('@'));
            if (yerliHisse.Length > 64 || yerliHisse.EndsWith(".")) return false;
            return true;
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (email.Length > 0 && !EmailDuzgundur(email))
                errorProvider1.SetError(txtEmail, Dil.T("E-poçt ünvanı yanlışdır. Məs: ad@mail.com"));
            else
                errorProvider1.SetError(txtEmail, "");
        }

        // ---------- FİN NÖMRƏSİ: yalnız böyük latın hərfləri və rəqəmlər, 7 simvol ----------
        private void txtFin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            // Kiçik hərf yazılsa avtomatik böyük hərfə çevrilir
            char c = char.ToUpperInvariant(e.KeyChar);

            // Yalnız latın hərfləri (A-Z) və rəqəmlər (0-9) qəbul olunur
            if (!((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')))
            {
                e.Handled = true;
                return;
            }

            e.KeyChar = c;
        }

        private static string FinTemizle(string metn)
        {
            if (string.IsNullOrEmpty(metn)) return "";

            var sb = new StringBuilder();
            foreach (char xam in metn)
            {
                char c = char.ToUpperInvariant(xam);
                if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))
                    sb.Append(c);
                if (sb.Length == FinUzunluq) break;
            }
            return sb.ToString();
        }

        private void txtFin_TextChanged(object sender, EventArgs e)
        {
            if (finYazilir) return;

            // Yapışdırılan mətndə də yalnız böyük latın hərfləri/rəqəmlər qalır, uzunluq 7-dir
            string temiz = FinTemizle(txtFin.Text);
            if (temiz == txtFin.Text) return;

            finYazilir = true;
            txtFin.Text = temiz;
            txtFin.SelectionStart = txtFin.Text.Length;
            finYazilir = false;
        }

        private static bool FinDuzgundur(string fin)
        {
            return !string.IsNullOrEmpty(fin) && FinFormati.IsMatch(fin);
        }

        private void txtFin_Leave(object sender, EventArgs e)
        {
            string fin = txtFin.Text.Trim();
            if (fin.Length > 0 && !FinDuzgundur(fin))
                errorProvider1.SetError(txtFin, Dil.T("FİN nömrəsi 7 simvol olmalıdır: yalnız böyük latın hərfləri və rəqəmlər. Məs: 5AB1CD2"));
            else
                errorProvider1.SetError(txtFin, "");
        }

        private decimal MeblegHesabla(Otaq otaq)
        {
            int gece;
            decimal otaqCem, xidmetCem, endirim;
            return Veriler.QiymetHesabla(
                otaq.Nomre,
                dtpGiris.Value.Date,
                dtpCixis.Value.Date,
                chkSeher.Checked,
                chkGece.Checked,
                chkWiFi.Checked,
                out gece, out otaqCem, out xidmetCem, out endirim);
        }

        // ===================== DÜYMƏLƏR =====================
        private void btnQeydiyyat_Click(object sender, EventArgs e)
        {
            if (!FormuYoxla())
            {
                Mesaj(Dil.T("Zəhmət olmasa xanaları düzgün doldurun."), true);
                SystemSounds.Hand.Play();
                return;
            }

            Otaq otaq = (Otaq)cmbOtaq.SelectedItem;

            var q = new Qonaq
            {
                Id = Veriler.YeniQonaqId(),
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                FinNomresi = txtFin.Text.Trim(),
                OtaqNo = otaq.Nomre,
                OtaqTipi = otaq.Tip,
                Giris = dtpGiris.Value.Date,
                Cixis = dtpCixis.Value.Date,
                QonaqSayi = (int)numQonaq.Value,
                SeherYemeyi = chkSeher.Checked,
                GeceYemeyi = chkGece.Checked,
                WiFi = chkWiFi.Checked,
                Mebleg = MeblegHesabla(otaq),
                Qeyd = rtbQeyd.Text.Trim(),
                Status = Veriler.StatusHesabla(dtpGiris.Value.Date, dtpCixis.Value.Date),
                OdenisUsulu = cmbOdenis.SelectedIndex == 1 ? "Kart" : "Nağd",
                Odenilmis = numOdenilmis.Value
            };

            Veriler.Qonaqlar.Add(q);
            Veriler.Saxla();

            GridDoldur(txtAxtar.Text);
            FormuTemizle();
            Mesaj(string.Format(Dil.T("Qonaq qeydiyyatdan keçirildi: {0} (ID: {1})"), q.TamAd, q.Id), false);
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            if (secilenId == null)
            {
                Mesaj(Dil.T("Əvvəlcə cədvəldən qonaq seçin."), true);
                return;
            }
            if (!FormuYoxla())
            {
                Mesaj(Dil.T("Zəhmət olmasa xanaları düzgün doldurun."), true);
                SystemSounds.Hand.Play();
                return;
            }

            Qonaq q = Veriler.QonaqTap(secilenId.Value);
            if (q == null)
            {
                Mesaj(Dil.T("Seçilmiş qonaq tapılmadı."), true);
                return;
            }

            Otaq otaq = (Otaq)cmbOtaq.SelectedItem;

            q.Ad = txtAd.Text.Trim();
            q.Soyad = txtSoyad.Text.Trim();
            q.Telefon = txtTelefon.Text.Trim();
            q.Email = txtEmail.Text.Trim();
            q.FinNomresi = txtFin.Text.Trim();
            q.OtaqNo = otaq.Nomre;
            q.OtaqTipi = otaq.Tip;
            q.Giris = dtpGiris.Value.Date;
            q.Cixis = dtpCixis.Value.Date;
            q.QonaqSayi = (int)numQonaq.Value;
            q.SeherYemeyi = chkSeher.Checked;
            q.GeceYemeyi = chkGece.Checked;
            q.WiFi = chkWiFi.Checked;
            q.Mebleg = MeblegHesabla(otaq);
            q.OdenisUsulu = cmbOdenis.SelectedIndex == 1 ? "Kart" : "Nağd";
            q.Odenilmis = numOdenilmis.Value;
            q.Qeyd = rtbQeyd.Text.Trim();
            if (q.Status != "Çıxış etdi")
                q.Status = Veriler.StatusHesabla(q.Giris, q.Cixis);

            Veriler.Saxla();

            int id = q.Id;
            GridDoldur(txtAxtar.Text);
            SetiriSec(id);
            Mesaj(Dil.T("Qonağın məlumatları yeniləndi."), false);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == null)
            {
                Mesaj(Dil.T("Silmək üçün əvvəlcə cədvəldən qonaq seçin."), true);
                return;
            }

            Qonaq q = Veriler.QonaqTap(secilenId.Value);
            if (q == null) return;

            DialogResult cavab = MessageBox.Show(
                string.Format(Dil.T("{0} adlı qonağın qeydiyyatını silmək istədiyinizə əminsiniz?"), q.TamAd),
                Dil.T("Silmə təsdiqi"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cavab != DialogResult.Yes) return;

            Veriler.Qonaqlar.Remove(q);
            Veriler.Saxla();

            GridDoldur(txtAxtar.Text);
            FormuTemizle();
            Mesaj(Dil.T("Qonaq qeydiyyatı silindi."), false);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            Mesaj(Dil.T("Form təmizləndi."), false);
        }
    }
}
