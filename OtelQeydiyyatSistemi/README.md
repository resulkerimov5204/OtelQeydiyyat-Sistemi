# Otel İdarəetmə Sistemi

Xəstəxana İdarəetmə Sistemi ilə eyni dizayn üslubunda (tünd firuzəyi tema, ağ kartlar, düz rəngli düymələr, yan menyu, Segoe UI şrifti) hazırlanmış C# Windows Forms layihəsi.

- **Platforma:** .NET 10 (`net10.0-windows`), Windows Forms
- **Namespace:** `OtelQeydiyyatSistemi`
- **Müəllif:** Resul Kerimov — 070-827-79-16 — rkerimov16@std.beu.edu.az
- **Demo giriş:** istifadəçi adı `admin`, şifrə `1234`

## İşə salma

```powershell
cd "C:\Users\kerim\Documents\Default Project\OtelQeydiyyatSistemi"
dotnet run
```

Və ya `OtelQeydiyyatSistemi.csproj` faylını Visual Studio-da açıb **F5** ilə başladın.

## Formalar

| Forma | Təyinatı |
|-------|----------|
| `LoginForm` | Giriş ekranı: istifadəçi adı və şifrənin yoxlanması, `ErrorProvider` ilə xəta göstərilməsi, şifrəni göstərmə, müəllif adı |
| `MainForm` | İdarəetmə paneli: statistika kartları (qonaq sayı, boş/dolu otaq, bu gün gələnlər), canlı saat, son qeydiyyatlar cədvəli, yan menyu, yuxarı menyu (`İdarəetmə`, `Parametrlər`, `Kömək`) |
| `QeydiyyatForm` | Qonaq qeydiyyatı: ad, soyad, telefon, e-poçt, FİN nömrəsi, otaq seçimi, giriş/çıxış tarixləri, qonaq sayı, xidmətlər (səhər/gecə yeməyi, Wi-Fi), ödəniş üsulu, ödənilmiş məbləğ və qalan borc, canlı qiymət hesabı, əlavə etmə / redaktə / silmə, axtarış |
| `QonaqlarForm` | Qonaqlar siyahısı: FİN nömrəsi, ödəniş üsulu, ödənilmiş məbləğ və qalıq borc sütunları, axtarış, status üzrə süzgəc (`Hamısı`, `Gözləyir`, `Aktiv`, `Çıxış etdi`), erkən çıxış, ödəniş əməliyyatı, qəbz, silmə |
| `OtaqlarForm` | Otaq xəritəsi: 10 otaq düyməsi, hər otaqda qonaq sayı (məskunlaşan / tutum), boş / dolu / bu gün çıxış vəziyyətinə görə rəngləmə, boş otağa kliklə qeydiyyat, dolu otaq üçün qonaq və ödəniş məlumatı |
| `HesabatlarForm` | Hesabatlar: tarix aralığı və status süzgəci, statistik kartlar, GDI+ diaqram (Standart, Lüks, Ailə), cədvəl, TXT ixracı, çap önizləməsi |
| `HaqqindaForm` | Layihə və müəllif (Resul Kerimov, əlaqə məlumatları) haqqında məlumat: mətn ölçüsü, rəng və şrift seçimi |
| `AyarlarForm` | `Parametrlər → Dil və şrift...`: interfeys dili (Azərbaycan, English, Русский) və proqram şriftinin seçilməsi; parametrlər `Data\ayarlar.txt` faylında saxlanılır |
| `OdenisForm` | Seçilmiş qonaq üçün ödəniş əməliyyatı: ödəniş üsulu (Nağd / Kart), ödənilmiş məbləğ və qalan borcun hesablanması |
| `QebzForm` | Ödəniş qəbzi: otel, qonaq, FİN, otaq, tarixlər, xidmətlər, ümumi məbləğ, ödənilmiş məbləğ, qalan borc, ödəniş üsulu və status; çap önizləməsi və TXT faylına saxlama |

## Otaqlar və qiymətlər

| Otaq | Tip | 1 gecəlik qiymət | Tutum |
|------|-----|------------------|-------|
| 101, 102, 109 | Standart | 60 AZN | 2 |
| 103 | Standart | 65 AZN | 2 |
| 104, 105, 110 | Lüks | 120 AZN | 2 |
| 106, 107, 111 | Ailə | 150 AZN | 4 |

**Xidmətlər:** səhər yeməyi — 10 AZN/gecə, gecə yeməyi — 15 AZN/gecə, Wi-Fi — 5 AZN/gecə. Transfer xidməti proqramdan çıxarılıb.

**Endirimlər:** 3–7 gecə qalma üçün 5%, 7 gecədən çox qalma üçün 10%.

Otaq məşğulluğu tarix aralıqlarının kəsişməsinə görə yoxlanılır; `Çıxış etdi` statuslu qeydlər otağı tutmur. Status giriş/çıxış tarixlərinə görə avtomatik təyin olunur.

## Ödəniş və qəbz

- Ödəniş üsulu: **Nağd** və ya **Kart**.
- Ödənilmiş məbləğ ümumi məbləğdən çox ola bilməz; qalan borc avtomatik `Ümumi məbləğ − Ödənilmiş məbləğ` kimi hesablanır.
- `QonaqlarForm`-da sətir seçib **Ödəniş et** düyməsi ilə ödənişi redaktə etmək, **Qəbz** düyməsi ilə qəbzi açmaq, çap etmək və ya TXT faylı kimi saxlamaq olar.
- Qəbz qonağın cari məlumatları əsasında yaradılır; qəbz nömrəsi qonağın ID-si ilə göstərilir.

## Dil və şrift

- Yuxarı menyudakı **Parametrlər → Dil və şrift...** pəncərəsindən interfeys dili seçilir: **Azərbaycan** (standart), **English**, **Русский**.
- Eyni pəncərədən proqramın şrift ailəsi dəyişdirilir (standart: Segoe UI); seçilmiş şrift bütün pəncərələrə, cədvəllərə və menyulara tətbiq olunur.
- Dil dəyişdirildikdə məlumat faylındakı kanonik dəyərlər (`Gözləyir`, `Aktiv`, `Çıxış etdi`, `Nağd`, `Kart`, `Standart`, `Lüks`, `Ailə`) dəyişmir — yalnız ekranda tərcümə olunur.

## Giriş sahələrinin yoxlanması

- **Telefon:** sahəyə yalnız rəqəm daxil etmək olar — hərflər və digər simvollar klaviaturadan qəbul edilmir. Nömrə avtomatik `0XX-XXX-XX-XX` formatına salınır (məs: `070-827-79-16`), 10 rəqəm və `0` ilə başlamaq tələb olunur. Köhnə `+994 XX XXX XX XX` formatındakı nömrələr açıldıqda avtomatik yeni formata çevrilir.
- **E-poçt:** daxil edilibsə, `ad@domen.uzantı` formatında olmalıdır (məs: `rkerimov16@std.beu.edu.az`); boşluq, iki ardıcıl nöqtə, `@` və ya domen olmadan qəbul edilmir.
- **FİN nömrəsi:** yalnız latın hərfləri (`A–Z`) və rəqəmlər (`0–9`) qəbul edilir; kiçik hərflər avtomatik böyük hərfə çevrilir, uzunluq 7 simvoldur (məs: `5AB1CD2`). Yapışdırılan mətn də təmizlənir və böyük hərflərə çevrilir. Daxil edilibsə, 7 simvoldan az/çox və ya yanlış simvol olduqda qəbul edilmir.
- Bütün sahələr fokusu itirən kimi `ErrorProvider` ilə yoxlanılır, həmçinin qeydiyyat/yeniləmə zamanı yenidən təsdiqlənir.

## Məlumatların saxlanması

- Bütün qeydiyyatlar proqram faylının yanındakı `Data\qonaqlar.txt` faylında UTF-8 kodlaşdırmasında, `|` ayırıcısı ilə saxlanılır.
- İlk işə salınmada fayl yoxdursa, 4 nümunə qeydiyyat avtomatik yaradılır.
- Qeydiyyat sətrində 20 sütun saxlanılır: ID, ad, soyad, telefon, e-poçt, FİN, otaq nömrəsi, otaq tipi, giriş, çıxış, qonaq sayı, səhər yeməyi, Wi-Fi, köhnə transfer sütunu (həmişə `0`), məbləğ, qeyd, status, gecə yeməyi, ödəniş üsulu, ödənilmiş məbləğ. Köhnə 17 sütunlu fayllar da oxunur (yeni sahələr üçün standart dəyərlər tətbiq olunur).
- Köhnə fayllarda rast gəlinən `108` / `Prezident` qeydləri yüklənərkən `110` / `Lüks` kimi normallaşdırılır, köhnə transfer daxil edilmiş məbləğlər yenidən hesablanır və fayl avtomatik yenilənir.
- Dil və şrift parametrləri `Data\ayarlar.txt` faylında saxlanılır.
- **İdarəetmə → Paneli yenilə** faylı yenidən oxuyur və paneli yeniləyir.

## Layihə strukturu

```
OtelQeydiyyatSistemi/
├── Program.cs                 # Giriş nöqtəsi
├── Theme.cs                   # Rənglər, düymə/cədvəl stilləri, şəkil yükləmə
├── Veriler.cs                 # Modellər (Otaq, Qonaq), fayl əməliyyatları, qiymət hesabı
├── Dil.cs                     # Azərbaycan / English / Русский tərcümələri
├── Ayarlar.cs                 # Dil və şrift parametrlərinin saxlanması və tətbiqi
├── LoginForm.cs / .Designer.cs
├── MainForm.cs / .Designer.cs
├── QeydiyyatForm.cs / .Designer.cs
├── QonaqlarForm.cs / .Designer.cs
├── OtaqlarForm.cs / .Designer.cs
├── HesabatlarForm.cs / .Designer.cs
├── HaqqindaForm.cs / .Designer.cs
├── AyarlarForm.cs / .Designer.cs
├── OdenisForm.cs / .Designer.cs
├── QebzForm.cs / .Designer.cs
├── Images/                    # Logo, banner, yan panel şəkli, menyu ikonları
└── OtelQeydiyyatSistemi.csproj
```
