using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace OtelQeydiyyatSistemi
{
    // ===================== MODEL SINIFLƏRİ =====================

    public class Otaq
    {
        public string Nomre { get; set; }
        public string Tip { get; set; }
        public decimal Qiymet { get; set; }      // 1 gecəlik qiymət (AZN)
        public int Tutum { get; set; }           // maksimum qonaq sayı

        public Otaq() { }

        public Otaq(string nomre, string tip, decimal qiymet, int tutum)
        {
            Nomre = nomre;
            Tip = tip;
            Qiymet = qiymet;
            Tutum = tutum;
        }

        public string TamAd
        {
            get { return Nomre + " — " + Tip; }
        }

        public override string ToString()
        {
            return TamAd + "  (" + Qiymet.ToString("0") + " AZN/gecə)";
        }
    }

    public class Qonaq
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string FinNomresi { get; set; }   // FİN nömrəsi: 7 simvol, böyük latın hərfləri və rəqəmlər
        public string OtaqNo { get; set; }
        public string OtaqTipi { get; set; }
        public DateTime Giris { get; set; }
        public DateTime Cixis { get; set; }
        public int QonaqSayi { get; set; }
        public bool SeherYemeyi { get; set; }
        public bool GeceYemeyi { get; set; }
        public bool WiFi { get; set; }
        public decimal Mebleg { get; set; }
        public string Qeyd { get; set; }
        public string Status { get; set; }       // "Gözləyir" / "Aktiv" / "Çıxış etdi"

        // Ödəniş məlumatları
        public string OdenisUsulu { get; set; }  // "Nağd" / "Kart"
        public decimal Odenilmis { get; set; }   // ödənilmiş məbləğ (AZN)

        public decimal QaliqBorcu
        {
            get { return Math.Max(0m, Mebleg - Odenilmis); }
        }

        public string TamAd
        {
            get { return (Ad + " " + Soyad).Trim(); }
        }

        public int Gece
        {
            get { return Math.Max(0, (Cixis.Date - Giris.Date).Days); }
        }
    }

    // ===================== VERİLƏRLƏ İŞLƏMƏ (Fayl əsaslı baza) =====================

    /// <summary>
    /// Bütün məlumatlar proqramın yanındakı Data qovluğunda sadə mətn faylında saxlanılır:
    /// qonaqlar.txt. Fayl UTF-8 kodlaşdırmasında yazılır.
    /// </summary>
    public static class Veriler
    {
        public static List<Qonaq> Qonaqlar { get; private set; } = new List<Qonaq>();
        public static List<Otaq> Otaqlar { get; private set; } = OtaqSiyahisiYarat();

        private static readonly char Ayirici = '|';
        private static readonly Encoding Kod = new UTF8Encoding(false);

        public static string DataQovluq
        {
            get { return Path.Combine(AppContext.BaseDirectory, "Data"); }
        }

        private static string QonaqFayl { get { return Path.Combine(DataQovluq, "qonaqlar.txt"); } }

        // ---------- Giriş yoxlaması ----------
        public static bool GirisYoxla(string istifadeci, string sifre)
        {
            return istifadeci == "admin" && sifre == "1234";
        }

        // ---------- Otaq siyahısı ----------
        private static List<Otaq> OtaqSiyahisiYarat()
        {
            return new List<Otaq>
            {
                new Otaq("101", "Standart",  60m, 2),
                new Otaq("102", "Standart",  60m, 2),
                new Otaq("103", "Standart",  65m, 2),
                new Otaq("104", "Lüks",     120m, 2),
                new Otaq("105", "Lüks",     120m, 2),
                new Otaq("106", "Ailə",     150m, 4),
                new Otaq("107", "Ailə",     150m, 4),
                new Otaq("109", "Standart",  60m, 2),
                new Otaq("110", "Lüks",     120m, 2),
                new Otaq("111", "Ailə",     150m, 4)
            };
        }

        // ---------- Köməkçi metodlar ----------
        public static Qonaq QonaqTap(int id)
        {
            foreach (var q in Qonaqlar)
                if (q.Id == id) return q;
            return null;
        }

        public static Otaq OtaqTap(string nomre)
        {
            foreach (var o in Otaqlar)
                if (o.Nomre == nomre) return o;
            return null;
        }

        public static int YeniQonaqId()
        {
            int max = 0;
            foreach (var q in Qonaqlar)
                if (q.Id > max) max = q.Id;
            return max + 1;
        }

        /// <summary>
        /// Otağın verilən tarix aralığında boş olub-olmadığını yoxlayır.
        /// xaricId — redaktə olunan qeydiyyatın öz ID-si (özünü toqquşma saymamaq üçün).
        /// </summary>
        public static bool OtaqTutulub(string otaqNo, DateTime giris, DateTime cixis, int? xaricId = null)
        {
            foreach (var q in Qonaqlar)
            {
                if (xaricId.HasValue && q.Id == xaricId.Value) continue;
                if (q.Status == "Çıxış etdi") continue;
                if (q.OtaqNo != otaqNo) continue;

                // Tarix aralıqları kəsişirsə otaq doludur
                if (q.Giris.Date < cixis.Date && giris.Date < q.Cixis.Date) return true;
            }
            return false;
        }

        /// <summary>Verilən tarix aralığı üçün boş otaqların siyahısı.</summary>
        public static List<Otaq> BosOtaqlar(DateTime giris, DateTime cixis, int? xaricId = null)
        {
            var netice = new List<Otaq>();
            foreach (var o in Otaqlar)
                if (!OtaqTutulub(o.Nomre, giris, cixis, xaricId)) netice.Add(o);
            return netice;
        }

        /// <summary>Bu gün otaqda qalan aktiv qonağı qaytarır (yoxdursa null).</summary>
        public static Qonaq OtaqdaQalan(string otaqNo)
        {
            DateTime buGun = DateTime.Today;
            foreach (var q in Qonaqlar)
            {
                if (q.OtaqNo != otaqNo) continue;
                if (q.Status == "Çıxış etdi") continue;
                if (q.Giris.Date <= buGun && buGun < q.Cixis.Date) return q;
            }
            return null;
        }

        /// <summary>Giriş tarixinə görə avtomatik status təyin edir.</summary>
        public static string StatusHesabla(DateTime giris, DateTime cixis)
        {
            DateTime buGun = DateTime.Today;
            if (buGun < giris.Date) return "Gözləyir";
            if (buGun >= cixis.Date) return "Çıxış etdi";
            return "Aktiv";
        }

        /// <summary>
        /// Gecə sayını, otaq məbləğini, xidmətləri və endirimi hesablayır.
        /// Qaytarır: yekun ödəniləcək məbləğ.
        /// </summary>
        public static decimal QiymetHesabla(string otaqNo, DateTime giris, DateTime cixis,
            bool seherYemeyi, bool geceYemeyi, bool wifi,
            out int gece, out decimal otaqCem, out decimal xidmetCem, out decimal endirim)
        {
            gece = Math.Max(0, (cixis.Date - giris.Date).Days);
            otaqCem = 0m;
            xidmetCem = 0m;
            endirim = 0m;

            Otaq otaq = OtaqTap(otaqNo);
            if (otaq == null || gece <= 0) return 0m;

            otaqCem = otaq.Qiymet * gece;

            if (seherYemeyi) xidmetCem += 10m * gece;
            if (geceYemeyi) xidmetCem += 15m * gece;
            if (wifi) xidmetCem += 5m * gece;

            decimal cem = otaqCem + xidmetCem;

            // 7 gecədən çox — 10%, 3–7 gecə — 5% endirim
            if (gece > 7) endirim = cem * 10m / 100m;
            else if (gece >= 3) endirim = cem * 5m / 100m;

            return cem - endirim;
        }

        // ---------- Bütün veriləri yükləmə / saxlama ----------
        public static void Yukle()
        {
            Directory.CreateDirectory(DataQovluq);

            if (!File.Exists(QonaqFayl))
            {
                NumuneVerilerYarat();
                Saxla();
                return;
            }

            bool migrasiyaLazimdir;
            Qonaqlar = QonaqlariOxu(out migrasiyaLazimdir);
            if (migrasiyaLazimdir) Saxla();
        }

        public static void Saxla()
        {
            Directory.CreateDirectory(DataQovluq);
            var setirler = new List<string>();

            foreach (var q in Qonaqlar)
            {
                setirler.Add(string.Join(Ayirici.ToString(), new string[]
                {
                    q.Id.ToString(),
                    Temizle(q.Ad),
                    Temizle(q.Soyad),
                    Temizle(q.Telefon),
                    Temizle(q.Email),
                    Temizle(q.FinNomresi),
                    Temizle(q.OtaqNo),
                    Temizle(q.OtaqTipi),
                    q.Giris.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    q.Cixis.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    q.QonaqSayi.ToString(),
                    q.SeherYemeyi ? "1" : "0",
                    q.WiFi ? "1" : "0",
                    "0", // köhnə Transfer sütunu (istifadə olunmur, uyğunluq üçün saxlanılır)
                    q.Mebleg.ToString("0.00", CultureInfo.InvariantCulture),
                    Temizle(q.Qeyd),
                    Temizle(q.Status),
                    q.GeceYemeyi ? "1" : "0",
                    Temizle(string.IsNullOrEmpty(q.OdenisUsulu) ? "Nağd" : q.OdenisUsulu),
                    q.Odenilmis.ToString("0.00", CultureInfo.InvariantCulture)
                }));
            }

            File.WriteAllLines(QonaqFayl, setirler, Kod);
        }

        private static List<Qonaq> QonaqlariOxu(out bool migrasiyaLazimdir)
        {
            migrasiyaLazimdir = false;
            var siyahi = new List<Qonaq>();
            if (!File.Exists(QonaqFayl)) return siyahi;

            foreach (string setir in File.ReadAllLines(QonaqFayl, Kod))
            {
                if (string.IsNullOrWhiteSpace(setir)) continue;
                string[] p = setir.Split(Ayirici);
                if (p.Length < 17) continue;

                try
                {
                    var q = new Qonaq
                    {
                        Id = int.Parse(p[0]),
                        Ad = p[1],
                        Soyad = p[2],
                        Telefon = p[3],
                        Email = p[4],
                        FinNomresi = p[5],
                        OtaqNo = p[6],
                        OtaqTipi = p[7],
                        Giris = DateTime.ParseExact(p[8], "yyyy-MM-dd", CultureInfo.InvariantCulture),
                        Cixis = DateTime.ParseExact(p[9], "yyyy-MM-dd", CultureInfo.InvariantCulture),
                        QonaqSayi = int.Parse(p[10]),
                        SeherYemeyi = p[11] == "1",
                        WiFi = p[12] == "1",
                        Mebleg = decimal.Parse(p[14], CultureInfo.InvariantCulture),
                        Qeyd = p[15],
                        Status = p[16],
                        GeceYemeyi = p.Length > 17 && p[17] == "1",
                        OdenisUsulu = p.Length > 18 && !string.IsNullOrWhiteSpace(p[18]) ? p[18] : "Nağd",
                        Odenilmis = p.Length > 19
                            ? decimal.Parse(p[19], CultureInfo.InvariantCulture)
                            : 0m
                    };

                    // Köhnə 13-cü sütun (Transfer) artıq istifadə olunmur; həmin sətirlərin məbləği yenidən hesablanır.
                    bool kohnoTransfer = p[13] == "1";
                    bool deyisdi = false;

                    Otaq otaq = OtaqTap(q.OtaqNo);
                    if (otaq == null || q.OtaqTipi == "Prezident")
                    {
                        // Silinmiş Prezident otağı (108) köhnə məlumatlarda Lüks otaqla əvəz olunur.
                        otaq = OtaqTap("110") ?? Otaqlar.FirstOrDefault();
                        if (otaq != null)
                        {
                            q.OtaqNo = otaq.Nomre;
                            q.OtaqTipi = otaq.Tip;
                            deyisdi = true;
                        }
                    }
                    else if (otaq.Tip != q.OtaqTipi)
                    {
                        q.OtaqTipi = otaq.Tip;
                        deyisdi = true;
                    }

                    if (otaq != null)
                    {
                        int dogruSay = Math.Max(1, Math.Min(q.QonaqSayi, otaq.Tutum));
                        if (dogruSay != q.QonaqSayi)
                        {
                            q.QonaqSayi = dogruSay;
                            deyisdi = true;
                        }
                    }

                    if (deyisdi || kohnoTransfer)
                    {
                        int gece;
                        decimal otaqCem, xidmetCem, endirim;
                        q.Mebleg = QiymetHesabla(q.OtaqNo, q.Giris, q.Cixis,
                            q.SeherYemeyi, q.GeceYemeyi, q.WiFi,
                            out gece, out otaqCem, out xidmetCem, out endirim);
                        if (q.Odenilmis > q.Mebleg) q.Odenilmis = q.Mebleg;
                        migrasiyaLazimdir = true;
                    }

                    siyahi.Add(q);
                }
                catch
                {
                    // zədələnmiş sətri ötürürük
                }
            }
            return siyahi;
        }

        /// <summary>Mətnin içindəki ayırıcı və sətir keçidini təmizləyir.</summary>
        private static string Temizle(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace('|', '/').Replace("\r", " ").Replace("\n", " ").Trim();
        }

        // ---------- İlk işə salma üçün nümunə məlumatlar ----------
        private static void NumuneVerilerYarat()
        {
            DateTime buGun = DateTime.Today;

            Qonaqlar = new List<Qonaq>
            {
                new Qonaq
                {
                    Id = 1, Ad = "Əli", Soyad = "Məmmədov",
                    Telefon = "050-123-45-67", Email = "ali@example.com",
                    FinNomresi = "5AB1CD2", OtaqNo = "101", OtaqTipi = "Standart",
                    Giris = buGun.AddDays(-2), Cixis = buGun.AddDays(1),
                    QonaqSayi = 2, SeherYemeyi = true, GeceYemeyi = true, WiFi = true,
                    Qeyd = "Yuxarı mərtəbə istəyir.", Status = "Aktiv"
                },
                new Qonaq
                {
                    Id = 2, Ad = "Nigar", Soyad = "Əliyeva",
                    Telefon = "055-234-56-78", Email = "nigar@example.com",
                    FinNomresi = "7XY2ZW3", OtaqNo = "104", OtaqTipi = "Lüks",
                    Giris = buGun, Cixis = buGun.AddDays(3),
                    QonaqSayi = 2, SeherYemeyi = true, GeceYemeyi = true, WiFi = true,
                    Qeyd = "", Status = "Aktiv"
                },
                new Qonaq
                {
                    Id = 3, Ad = "Rəşad", Soyad = "Hüseynov",
                    Telefon = "051-345-67-89", Email = "rashad@example.com",
                    FinNomresi = "3QR4ST5", OtaqNo = "106", OtaqTipi = "Ailə",
                    Giris = buGun.AddDays(1), Cixis = buGun.AddDays(5),
                    QonaqSayi = 4, SeherYemeyi = true, GeceYemeyi = false, WiFi = false,
                    Qeyd = "Uşaq çarpayısı lazımdır.", Status = "Gözləyir"
                },
                new Qonaq
                {
                    Id = 4, Ad = "Leyla", Soyad = "Quliyeva",
                    Telefon = "070-456-78-90", Email = "leyla@example.com",
                    FinNomresi = "9MN6KL8", OtaqNo = "105", OtaqTipi = "Lüks",
                    Giris = buGun.AddDays(-1), Cixis = buGun.AddDays(2),
                    QonaqSayi = 2, SeherYemeyi = true, GeceYemeyi = true, WiFi = true,
                    Qeyd = "Hava limanından qarşılama.", Status = "Aktiv"
                }
            };

            // Nümunə məbləğləri dəqiq hesablayırıq
            foreach (var q in Qonaqlar)
            {
                int gece;
                decimal otaqCem, xidmetCem, endirim;
                q.Mebleg = QiymetHesabla(q.OtaqNo, q.Giris, q.Cixis, q.SeherYemeyi, q.GeceYemeyi, q.WiFi,
                    out gece, out otaqCem, out xidmetCem, out endirim);
            }

            // Nümunə ödənişlər: bəziləri tam, bəziləri qismən ödənilib
            Qonaqlar[0].OdenisUsulu = "Nağd"; Qonaqlar[0].Odenilmis = Qonaqlar[0].Mebleg;
            Qonaqlar[1].OdenisUsulu = "Kart"; Qonaqlar[1].Odenilmis = 300m;
            Qonaqlar[2].OdenisUsulu = "Nağd"; Qonaqlar[2].Odenilmis = 0m;
            Qonaqlar[3].OdenisUsulu = "Kart"; Qonaqlar[3].Odenilmis = Qonaqlar[3].Mebleg;
        }
    }
}
