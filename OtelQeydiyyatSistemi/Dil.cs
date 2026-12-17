using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OtelQeydiyyatSistemi
{
    /// <summary>
    /// Çoxdilli interfeys: Azərbaycan (az), English (en), Русский (ru).
    /// Açar kimi Azərbaycan dilindəki orijinal mətn saxlanılır.
    /// </summary>
    public static class Dil
    {
        public static string Cari = "az";

        // Açar: az mətn; dəyər: [0] = English, [1] = Русский
        private static readonly Dictionary<string, string[]> Luget = new Dictionary<string, string[]>
        {
            // ---------- Giriş ekranı ----------
            { "Xoş gəlmisiniz!", new[] { "Welcome!", "Добро пожаловать!" } },
            { "Otel İdarəetmə Sisteminə daxil olun", new[] { "Sign in to the Hotel Management System", "Войдите в систему управления отелем" } },
            { "İstifadəçi adı", new[] { "Username", "Имя пользователя" } },
            { "İstifadəçi adınızı daxil edin", new[] { "Enter your username", "Введите имя пользователя" } },
            { "Şifrə", new[] { "Password", "Пароль" } },
            { "Şifrənizi daxil edin", new[] { "Enter your password", "Введите пароль" } },
            { "Şifrəni göstər", new[] { "Show password", "Показать пароль" } },
            { "Daxil ol", new[] { "Sign in", "Войти" } },
            { "© 2026 Otel İdarəetmə Sistemi  •  Resul Kerimov", new[] { "© 2026 Hotel Management System  •  Resul Kerimov", "© 2026 Система управления отелем  •  Ресул Керимов" } },
            { "Otel Sistemi — Giriş", new[] { "Hotel System — Sign in", "Система отеля — Вход" } },
            { "İstifadəçi adı boş ola bilməz.", new[] { "Username cannot be empty.", "Имя пользователя не может быть пустым." } },
            { "Şifrə boş ola bilməz.", new[] { "Password cannot be empty.", "Пароль не может быть пустым." } },
            { "İstifadəçi adı və ya şifrə yanlışdır!", new[] { "Incorrect username or password!", "Неверное имя пользователя или пароль!" } },
            { "Yanlış şifrə.", new[] { "Wrong password.", "Неверный пароль." } },

            // ---------- Ümumi ----------
            { "Xəta", new[] { "Error", "Ошибка" } },
            { "Xəbərdarlıq", new[] { "Warning", "Предупреждение" } },
            { "Məlumat", new[] { "Information", "Информация" } },
            { "Bəli", new[] { "Yes", "Да" } },
            { "Xeyr", new[] { "No", "Нет" } },
            { "OK", new[] { "OK", "ОК" } },
            { "Bağla", new[] { "Close", "Закрыть" } },
            { "Yenilə", new[] { "Update", "Обновить" } },
            { "Sil", new[] { "Delete", "Удалить" } },
            { "Təmizlə", new[] { "Clear", "Очистить" } },
            { "Yadda saxla", new[] { "Save", "Сохранить" } },
            { "Ləğv et", new[] { "Cancel", "Отмена" } },
            { "Nağd", new[] { "Cash", "Наличные" } },
            { "Kart", new[] { "Card", "Карта" } },
            { "gecə", new[] { "nights", "ночей" } },
            { "AZN/gecə", new[] { "AZN/night", "AZN/ночь" } },
            { "nəfər", new[] { "guests", "гостей" } },
            { "xidmətlər", new[] { "services", "услуги" } },
            { "endirim", new[] { "discount", "скидка" } },
            { "otaq", new[] { "room", "номер" } },

            // ---------- Status və otaq tipləri ----------
            { "Hamısı", new[] { "All", "Все" } },
            { "Gözləyir", new[] { "Pending", "Ожидает" } },
            { "Aktiv", new[] { "Active", "Активный" } },
            { "Çıxış etdi", new[] { "Checked out", "Выехал" } },
            { "Standart", new[] { "Standard", "Стандарт" } },
            { "Lüks", new[] { "Luxury", "Люкс" } },
            { "Ailə", new[] { "Family", "Семейный" } },

            // ---------- Əsas pəncərə ----------
            { "OTEL", new[] { "HOTEL", "ОТЕЛЬ" } },
            { "İdarəetmə Sistemi", new[] { "Management System", "Система управления" } },
            { "MENYU", new[] { "MENU", "МЕНЮ" } },
            { "İdarəetmə paneli", new[] { "Dashboard", "Панель управления" } },
            { "İdarəetmə Paneli", new[] { "Dashboard", "Панель управления" } },
            { "Qeydiyyat", new[] { "Registration", "Регистрация" } },
            { "Qonaqlar", new[] { "Guests", "Гости" } },
            { "Otaqlar", new[] { "Rooms", "Номера" } },
            { "Hesabatlar", new[] { "Reports", "Отчёты" } },
            { "Haqqında", new[] { "About", "О программе" } },
            { "Çıxış", new[] { "Log out", "Выход" } },
            { "Qəbul", new[] { "Reception", "Ресепшн" } },
            { "24/7 açıqdır", new[] { "Open 24/7", "Открыто 24/7" } },
            { "Otel Sistemi — İdarəetmə Paneli", new[] { "Hotel System — Dashboard", "Система отеля — Панель управления" } },
            { "Otelin ümumi vəziyyəti", new[] { "Hotel overview", "Общее состояние отеля" } },
            { "OTEL İDARƏETMƏ SİSTEMİ", new[] { "HOTEL MANAGEMENT SYSTEM", "СИСТЕМА УПРАВЛЕНИЯ ОТЕЛЕМ" } },
            { "Xoş gəlmisiniz, Admin!", new[] { "Welcome, Admin!", "Добро пожаловать, Admin!" } },
            { "Qonaq qeydiyyatı, otaq vəziyyəti və hesabatları buradan idarə edin.", new[] { "Manage guest registrations, room status and reports from here.", "Управляйте регистрацией гостей, состоянием номеров и отчётами здесь." } },
            { "Ümumi qonaqlar", new[] { "Total guests", "Всего гостей" } },
            { "Boş otaqlar", new[] { "Available rooms", "Свободные номера" } },
            { "Dolu otaqlar", new[] { "Occupied rooms", "Занятые номера" } },
            { "Bu gün gələnlər", new[] { "Arrivals today", "Прибытия сегодня" } },
            { "Son qeydiyyatlar", new[] { "Recent registrations", "Последние регистрации" } },
            { "Tarix", new[] { "Date", "Дата" } },
            { "Qonaq", new[] { "Guest", "Гость" } },
            { "Otaq", new[] { "Room", "Номер" } },
            { "Giriş", new[] { "Check-in", "Заезд" } },
            { "Gecə", new[] { "Nights", "Ночей" } },
            { "Məbləğ", new[] { "Amount", "Сумма" } },
            { "Status", new[] { "Status", "Статус" } },
            { "Hazırdır.", new[] { "Ready.", "Готово." } },
            { "İstifadəçi: admin", new[] { "User: admin", "Пользователь: admin" } },
            { "Müəllif: Resul Kerimov", new[] { "Author: Resul Kerimov", "Автор: Ресул Керимов" } },
            { "&İdarəetmə", new[] { "&Management", "&Управление" } },
            { "&Kömək", new[] { "&Help", "&Помощь" } },
            { "&Parametrlər", new[] { "&Settings", "&Настройки" } },
            { "Parametrlər", new[] { "Settings", "Настройки" } },
            { "Dil və şrift...", new[] { "Language & font...", "Язык и шрифт..." } },
            { "Paneli yenilə", new[] { "Refresh dashboard", "Обновить панель" } },
            { "Məlumatlar yenidən yükləndi.", new[] { "Data reloaded.", "Данные перезагружены." } },
            { "Sistemdən çıxmaq istədiyinizə əminsiniz?", new[] { "Are you sure you want to log out?", "Вы уверены, что хотите выйти?" } },
            { "Son yenilənmə:", new[] { "Last update:", "Последнее обновление:" } },
            { "bazar", new[] { "Sunday", "воскресенье" } },
            { "bazar ertəsi", new[] { "Monday", "понедельник" } },
            { "çərşənbə axşamı", new[] { "Tuesday", "вторник" } },
            { "çərşənbə", new[] { "Wednesday", "среда" } },
            { "cümə axşamı", new[] { "Thursday", "четверг" } },
            { "cümə", new[] { "Friday", "пятница" } },
            { "şənbə", new[] { "Saturday", "суббота" } },

            // ---------- Qeydiyyat formu ----------
            { "Qonaq Qeydiyyatı", new[] { "Guest Registration", "Регистрация гостя" } },
            { "Yeni qonaq qeydiyyatdan keçirin, məlumatları redaktə edin və ya silin.", new[] { "Register a new guest, edit or delete records.", "Зарегистрируйте нового гостя, редактируйте или удаляйте записи." } },
            { "Ad *", new[] { "First name *", "Имя *" } },
            { "Soyad *", new[] { "Last name *", "Фамилия *" } },
            { "Telefon *", new[] { "Phone *", "Телефон *" } },
            { "E-poçt", new[] { "Email", "Эл. почта" } },
            { "FİN nömrəsi", new[] { "FIN code", "Код FIN" } },
            { "Otaq *", new[] { "Room *", "Номер *" } },
            { "Giriş tarixi *", new[] { "Check-in date *", "Дата заезда *" } },
            { "Çıxış tarixi *", new[] { "Check-out date *", "Дата выезда *" } },
            { "Qonaq sayı *", new[] { "Number of guests *", "Количество гостей *" } },
            { "Əlavə xidmətlər", new[] { "Extra services", "Дополнительные услуги" } },
            { "Qeyd", new[] { "Note", "Примечание" } },
            { "Məs: Əli", new[] { "e.g. Ali", "Напр.: Али" } },
            { "Məs: Məmmədov", new[] { "e.g. Mammadov", "Напр.: Мамедов" } },
            { "Məs: 5AB1CD2", new[] { "e.g. 5AB1CD2", "Напр.: 5AB1CD2" } },
            { "Səhər yeməyi", new[] { "Breakfast", "Завтрак" } },
            { "Gecə yeməyi", new[] { "Dinner", "Ужин" } },
            { "Ödəniş üsulu", new[] { "Payment method", "Способ оплаты" } },
            { "Ödənilmiş məbləğ", new[] { "Paid amount", "Оплаченная сумма" } },
            { "Qalan borc: 0.00 AZN", new[] { "Remaining debt: 0.00 AZN", "Остаток долга: 0.00 AZN" } },
            { "Məbləğ: 0.00 AZN", new[] { "Amount: 0.00 AZN", "Сумма: 0.00 AZN" } },
            { "Məbləğ:", new[] { "Amount:", "Сумма:" } },
            { "Qalan borc:", new[] { "Remaining debt:", "Остаток долга:" } },
            { "Otaq seçin və tarixləri qeyd edin.", new[] { "Select a room and set the dates.", "Выберите номер и укажите даты." } },
            { "Bu tarixlər üçün boş otaq yoxdur.", new[] { "No available rooms for these dates.", "На эти даты нет свободных номеров." } },
            { "Çıxış tarixi giriş tarixindən sonra olmalıdır.", new[] { "Check-out date must be after check-in date.", "Дата выезда должна быть позже даты заезда." } },
            { "Ad, soyad, otaq və ya telefon ilə axtar...", new[] { "Search by name, room or phone...", "Поиск по имени, номеру или телефону..." } },
            { "Ümumi: 0 qeydiyyat", new[] { "Total: 0 registrations", "Всего: 0 регистраций" } },
            { "Seçilmiş qonaq: yoxdur", new[] { "Selected guest: none", "Выбранный гость: нет" } },
            { "Seçilmiş qonaq:", new[] { "Selected guest:", "Выбранный гость:" } },
            { "Ümumi gəlir: 0.00 AZN", new[] { "Total revenue: 0.00 AZN", "Общий доход: 0.00 AZN" } },
            { "Ümumi gəlir:", new[] { "Total revenue:", "Общий доход:" } },
            { "Məlumatları dəyişmək və ya silmək üçün cədvəldən qonaq seçin.", new[] { "Select a guest from the table to edit or delete.", "Выберите гостя в таблице, чтобы изменить или удалить запись." } },
            { "Qonaq Qeydiyyatı — Otel Sistemi", new[] { "Guest Registration — Hotel System", "Регистрация гостя — Система отеля" } },
            { "Tip", new[] { "Type", "Тип" } },
            { "Ümumi:", new[] { "Total:", "Всего:" } },
            { "Tapıldı:", new[] { "Found:", "Найдено:" } },
            { "qeydiyyat", new[] { "registrations", "регистраций" } },

            // ---------- Qonaqlar formu ----------
            { "Qonaqlar — Otel Sistemi", new[] { "Guests — Hotel System", "Гости — Система отеля" } },
            { "Bütün qeydiyyatlar, status filtri və qonağın çıxış (checkout) əməliyyatı.", new[] { "All registrations, status filter and guest checkout.", "Все регистрации, фильтр по статусу и выселение гостя." } },
            { "Ad, soyad, FIN, telefon və ya otaq ilə axtar...", new[] { "Search by name, FIN, phone or room...", "Поиск по имени, FIN, телефону или номеру..." } },
            { "Aktiv: 0   |   Bu gün çıxış: 0   |   Ümumi gəlir: 0.00 AZN", new[] { "Active: 0   |   Check-outs today: 0   |   Total revenue: 0.00 AZN", "Активные: 0   |   Выезд сегодня: 0   |   Общий доход: 0.00 AZN" } },
            { "Çıxış et", new[] { "Check out", "Выселить" } },
            { "Ödəniş et", new[] { "Make payment", "Оплатить" } },
            { "Qəbz", new[] { "Receipt", "Квитанция" } },
            { "Telefon", new[] { "Phone", "Телефон" } },
            { "Ödəniş", new[] { "Payment", "Оплата" } },
            { "Ödənilib", new[] { "Paid", "Оплачено" } },
            { "Qalıq borc", new[] { "Balance due", "Остаток долга" } },
            { "FIN", new[] { "FIN", "FIN" } },

            // ---------- Otaqlar formu ----------
            { "Otaqlar — Otel Sistemi", new[] { "Rooms — Hotel System", "Номера — Система отеля" } },
            { "Otaqların Vəziyyəti", new[] { "Room Status", "Состояние номеров" } },
            { "Bu gün otaqlarda qalan qonaqlar. Boş otağa klikləyərək qeydiyyat aça bilərsiniz.", new[] { "Guests staying in rooms today. Click an empty room to open registration.", "Гости, проживающие в номерах сегодня. Нажмите на свободный номер, чтобы открыть регистрацию." } },
            { "Ümumi: 0 otaq   |   Boş: 0   |   Dolu: 0", new[] { "Total: 0 rooms   |   Free: 0   |   Occupied: 0", "Всего: 0 номеров   |   Свободно: 0   |   Занято: 0" } },
            { "Yaşıl — boş otaq, qırmızı — dolu otaq, sarı — bu gün çıxış edəcək qonaq.", new[] { "Green — free room, red — occupied room, yellow — guest checking out today.", "Зелёный — свободный номер, красный — занятый номер, жёлтый — гость выезжает сегодня." } },
            { "Yeni qeydiyyat", new[] { "New registration", "Новая регистрация" } },
            { "OTAQ", new[] { "ROOM", "НОМЕР" } },
            { "BOŞ", new[] { "FREE", "СВОБОДЕН" } },
            { "DOLU", new[] { "OCCUPIED", "ЗАНЯТ" } },
            { "BU GÜN ÇIXIŞ", new[] { "CHECK-OUT TODAY", "ВЫЕЗД СЕГОДНЯ" } },
            { "Tutum:", new[] { "Capacity:", "Вместимость:" } },
            { "Qonaq:", new[] { "Guest:", "Гость:" } },
            { "Boş:", new[] { "Free:", "Свободно:" } },
            { "Dolu:", new[] { "Occupied:", "Занято:" } },
            { "otaq sayı", new[] { "rooms", "номеров" } },
            { "hazırda doludur.", new[] { "is currently occupied.", "сейчас занят." } },
            { "Ödənilib:", new[] { "Paid:", "Оплачено:" } },

            // ---------- Hesabatlar formu ----------
            { "Hesabatlar — Otel Sistemi", new[] { "Reports — Hotel System", "Отчёты — Система отеля" } },
            { "Tarix aralığı və status üzrə qonaq hesabatı, gəlir statistikası, ixrac və çap.", new[] { "Guest report by date range and status, revenue statistics, export and print.", "Отчёт по гостям за период и по статусу, статистика доходов, экспорт и печать." } },
            { "Başlanğıc tarix", new[] { "Start date", "Начальная дата" } },
            { "Son tarix", new[] { "End date", "Конечная дата" } },
            { "Filtrə", new[] { "Filter", "Фильтровать" } },
            { "Sıfırla", new[] { "Reset", "Сбросить" } },
            { "Nəticə: 0 qeydiyyat", new[] { "Result: 0 registrations", "Результат: 0 регистраций" } },
            { "Nəticə:", new[] { "Result:", "Результат:" } },
            { "Qonaq sayı", new[] { "Guest count", "Количество гостей" } },
            { "Gecə sayı", new[] { "Night count", "Количество ночей" } },
            { "Ümumi gəlir", new[] { "Total revenue", "Общий доход" } },
            { "Orta gecəlik gəlir", new[] { "Average nightly revenue", "Средний доход за ночь" } },
            { "Seçilmiş dövr üzrə məlumat yoxdur.", new[] { "No data for the selected period.", "Нет данных за выбранный период." } },
            { "TXT ixrac", new[] { "Export TXT", "Экспорт TXT" } },
            { "Çap et", new[] { "Print", "Печать" } },
            { "Son tarix başlanğıc tarixindən əvvəl ola bilməz.", new[] { "End date cannot be earlier than start date.", "Конечная дата не может быть раньше начальной." } },
            { "İxrac üçün məlumat yoxdur.", new[] { "No data to export.", "Нет данных для экспорта." } },
            { "Çap üçün məlumat yoxdur.", new[] { "No data to print.", "Нет данных для печати." } },
            { "Hesabat fayla yazıldı:", new[] { "Report saved to file:", "Отчёт сохранён в файл:" } },
            { "İxrac", new[] { "Export", "Экспорт" } },
            { "Seçilmiş dövr üzrə:", new[] { "For the selected period:", "За выбранный период:" } },
            { "qonaq", new[] { "guests", "гостей" } },
            { "ümumi gəlir", new[] { "total revenue", "общий доход" } },
            { "Otaq növləri üzrə gəlir (AZN)", new[] { "Revenue by room type (AZN)", "Доход по типам номеров (AZN)" } },
            { "Hesabatı fayla yaz", new[] { "Save report to file", "Сохранить отчёт в файл" } },
            { "OTEL HESABATI", new[] { "HOTEL REPORT", "ОТЧЁТ ОТЕЛЯ" } },
            { "Otel Hesabatı", new[] { "Hotel Report", "Отчёт отеля" } },
            { "Dövr:", new[] { "Period:", "Период:" } },
            { "Status filtri:", new[] { "Status filter:", "Фильтр по статусу:" } },
            { "Qonaq sayı:", new[] { "Guest count:", "Количество гостей:" } },
            { "Gecə sayı:", new[] { "Night count:", "Количество ночей:" } },
            { "Orta gecəlik gəlir:", new[] { "Average nightly revenue:", "Средний доход за ночь:" } },
            { "Hesabat tarixi:", new[] { "Report date:", "Дата отчёта:" } },
            { "ID | Qonaq | Otaq | Tip | Giriş | Çıxış | Gecə | Məbləğ (AZN) | Status", new[] { "ID | Guest | Room | Type | Check-in | Check-out | Nights | Amount (AZN) | Status", "ID | Гость | Номер | Тип | Заезд | Выезд | Ночей | Сумма (AZN) | Статус" } },
            { "ID | Qonaq | FIN | Otaq | Tip | Giriş | Çıxış | Gecə | Məbləğ (AZN) | Status", new[] { "ID | Guest | FIN | Room | Type | Check-in | Check-out | Nights | Amount (AZN) | Status", "ID | Гость | FIN | Номер | Тип | Заезд | Выезд | Ночей | Сумма (AZN) | Статус" } },

            // ---------- Haqqında formu ----------
            { "Haqqında — Otel Sistemi", new[] { "About — Hotel System", "О программе — Система отеля" } },
            { "Layihə Haqqında", new[] { "About the Project", "О проекте" } },
            { "Otel İdarəetmə Sistemi — C# Windows Forms kurs layihəsi", new[] { "Hotel Management System — C# Windows Forms course project", "Система управления отелем — курсовой проект C# Windows Forms" } },
            { "Mətn ölçüsü:", new[] { "Text size:", "Размер текста:" } },
            { "Mətn rəngi", new[] { "Text color", "Цвет текста" } },
            { "Şrift seç", new[] { "Choose font", "Выбрать шрифт" } },
            { "Hazırladı: Resul Kerimov   |   Əlaqə: 070-827-79-16   |   rkerimov16@std.beu.edu.az", new[] { "Prepared by: Resul Kerimov   |   Contact: 070-827-79-16   |   rkerimov16@std.beu.edu.az", "Подготовил: Ресул Керимов   |   Контакт: 070-827-79-16   |   rkerimov16@std.beu.edu.az" } },
            { "Otel İdarəetmə Sistemi", new[] { "Hotel Management System", "Система управления отелем" } },
            { "Müasir proqramlaşdırma dilləri I (KOMP 359) — sərbəst iş layihəsi", new[] { "Modern Programming Languages I (KOMP 359) — independent project", "Современные языки программирования I (KOMP 359) — самостоятельный проект" } },
            { "Layihənin məqsədi", new[] { "Project goal", "Цель проекта" } },
            { "C# Windows Forms mühitində otel üçün qonaq, otaq və qeydiyyat idarəetmə sisteminin hazırlanması.", new[] { "Development of a guest, room and registration management system for a hotel in C# Windows Forms.", "Разработка системы управления гостями, номерами и регистрацией для отеля на C# Windows Forms." } },
            { "Əsas imkanlar", new[] { "Key features", "Основные возможности" } },
            { "• Giriş ekranı: istifadəçi adı və şifrənin yoxlanması, ErrorProvider ilə xəta göstərilməsi", new[] { "• Login screen: username and password verification, errors shown with ErrorProvider", "• Экран входа: проверка имени пользователя и пароля, ошибки через ErrorProvider" } },
            { "• İdarəetmə paneli: statistika kartları, canlı saat və son qeydiyyatlar cədvəli", new[] { "• Dashboard: statistic cards, live clock and recent registrations table", "• Панель управления: карточки статистики, часы и таблица последних регистраций" } },
            { "• Qeydiyyat: qonaq məlumatlarının daxil edilməsi, FİN nömrəsi (7 simvol, böyük hərf/rəqəm), otaq seçimi, gecə sayına görə qiymətin avtomatik hesablanması", new[] { "• Registration: guest details, FIN code (7 characters, uppercase letters/digits), room selection, automatic price calculation per night", "• Регистрация: данные гостя, код FIN (7 символов, заглавные буквы/цифры), выбор номера, автоматический расчёт цены за ночь" } },
            { "• Qonaqlar: axtarış, status üzrə süzgəc, erkən çıxış və silmə", new[] { "• Guests: search, status filter, checkout and delete", "• Гости: поиск, фильтр по статусу, выселение и удаление" } },
            { "• Otaqlar: otaqların xəritəsi, boş/dolu vəziyyətinə görə rəngləmə, otağa birbaşa qeydiyyat", new[] { "• Rooms: room map, color coding by free/occupied status, direct registration from a room", "• Номера: карта номеров, цветовая индикация свободен/занят, регистрация из номера" } },
            { "• Hesabatlar: tarix aralığına görə süzgəc, statistik göstəricilər, diaqram, TXT ixracı və çap", new[] { "• Reports: date range filter, statistics, chart, TXT export and printing", "• Отчёты: фильтр по датам, статистика, диаграмма, экспорт TXT и печать" } },
            { "• Ödəniş sistemi: nağd/kart, ödənilmiş məbləğ, qalan borc və qəbz", new[] { "• Payments: cash/card, paid amount, remaining debt and receipt", "• Оплата: наличные/карта, оплаченная сумма, остаток долга и квитанция" } },
            { "• Dil və şrift: Azərbaycan, English, Русский; şriftin dəyişdirilməsi", new[] { "• Language and font: Azerbaijani, English, Russian; font selection", "• Язык и шрифт: азербайджанский, английский, русский; выбор шрифта" } },
            { "• Bütün məlumatlar Data qovluğundakı qonaqlar.txt faylında saxlanılır", new[] { "• All data is stored in qonaqlar.txt in the Data folder", "• Все данные хранятся в файле qonaqlar.txt в папке Data" } },
            { "Qiymət qaydaları", new[] { "Pricing rules", "Правила цен" } },
            { "Standart — 60 AZN (101, 102), Lüks — 120 AZN (103, 104, 105, 109, 110), Ailə — 150 AZN (106, 107, 111).", new[] { "Standard — 60 AZN (101, 102), Luxury — 120 AZN (103, 104, 105, 109, 110), Family — 150 AZN (106, 107, 111).", "Стандарт — 60 AZN (101, 102), Люкс — 120 AZN (103, 104, 105, 109, 110), Семейный — 150 AZN (106, 107, 111)." } },
            { "Səhər yeməyi 10 AZN/gecə, gecə yeməyi 15 AZN/gecə, Wi-Fi 5 AZN/gecə.", new[] { "Breakfast 10 AZN/night, dinner 15 AZN/night, Wi-Fi 5 AZN/night.", "Завтрак 10 AZN/ночь, ужин 15 AZN/ночь, Wi-Fi 5 AZN/ночь." } },
            { "3–7 gecə üçün 5%, 7 gecədən çox qalma üçün 10% endirim tətbiq olunur.", new[] { "5% discount for 3–7 nights, 10% for stays over 7 nights.", "Скидка 5% за 3–7 ночей, 10% за проживание более 7 ночей." } },
            { "İstifadə olunan WinForms alətləri", new[] { "WinForms tools used", "Используемые средства WinForms" } },
            { "Form, Panel, Label, TextBox, RichTextBox, ComboBox, CheckBox, NumericUpDown, DateTimePicker, PictureBox, TrackBar, Button, DataGridView, MenuStrip, StatusStrip, Timer, ErrorProvider, ColorDialog, FontDialog, SaveFileDialog, PrintDocument, PrintPreviewDialog, MessageBox.", new[] { "Form, Panel, Label, TextBox, RichTextBox, ComboBox, CheckBox, NumericUpDown, DateTimePicker, PictureBox, TrackBar, Button, DataGridView, MenuStrip, StatusStrip, Timer, ErrorProvider, ColorDialog, FontDialog, SaveFileDialog, PrintDocument, PrintPreviewDialog, MessageBox.", "Form, Panel, Label, TextBox, RichTextBox, ComboBox, CheckBox, NumericUpDown, DateTimePicker, PictureBox, TrackBar, Button, DataGridView, MenuStrip, StatusStrip, Timer, ErrorProvider, ColorDialog, FontDialog, SaveFileDialog, PrintDocument, PrintPreviewDialog, MessageBox." } },
            { "Müəllif", new[] { "Author", "Автор" } },
            { "Hazırladı: Resul Kerimov", new[] { "Prepared by: Resul Kerimov", "Подготовил: Ресул Керимов" } },
            { "Telefon: 070-827-79-16", new[] { "Phone: 070-827-79-16", "Телефон: 070-827-79-16" } },
            { "E-poçt: rkerimov16@std.beu.edu.az", new[] { "Email: rkerimov16@std.beu.edu.az", "Эл. почта: rkerimov16@std.beu.edu.az" } },

            // ---------- Parametrlər formu ----------
            { "Dil və şrift parametrləri", new[] { "Language and font settings", "Настройки языка и шрифта" } },
            { "Dil", new[] { "Language", "Язык" } },
            { "Şrift", new[] { "Font", "Шрифт" } },
            { "Cari şrift:", new[] { "Current font:", "Текущий шрифт:" } },
            { "Seçilmiş dil və şrift bütün pəncərələrə tətbiq olunur.", new[] { "The selected language and font are applied to all windows.", "Выбранный язык и шрифт применяются ко всем окнам." } },
            { "İlkin şrift", new[] { "Default font", "Шрифт по умолчанию" } },
            { "Dil və şrift dəyişdirildi.", new[] { "Language and font changed.", "Язык и шрифт изменены." } },

            // ---------- Ödəniş formu ----------
            { "Ödəniş əməliyyatı", new[] { "Payment", "Оплата" } },
            { "Ümumi məbləğ:", new[] { "Total amount:", "Общая сумма:" } },
            { "Ödənilmiş məbləğ ümumi məbləğdən çox ola bilməz.", new[] { "Paid amount cannot exceed the total amount.", "Оплаченная сумма не может превышать общую сумму." } },
            { "Ödəniş məlumatları yeniləndi.", new[] { "Payment details updated.", "Данные оплаты обновлены." } },
            { "Otaq:", new[] { "Room:", "Номер:" } },

            // ---------- Qəbz formu ----------
            { "Qəbz — Otel Sistemi", new[] { "Receipt — Hotel System", "Квитанция — Система отеля" } },
            { "Saxla", new[] { "Save", "Сохранить" } },
            { "QƏBZ", new[] { "RECEIPT", "КВИТАНЦИЯ" } },
            { "Qəbz №:", new[] { "Receipt No:", "Квитанция №:" } },
            { "Tarix:", new[] { "Date:", "Дата:" } },
            { "Telefon:", new[] { "Phone:", "Телефон:" } },
            { "FİN:", new[] { "FIN:", "FIN:" } },
            { "Tip:", new[] { "Type:", "Тип:" } },
            { "Giriş:", new[] { "Check-in:", "Заезд:" } },
            { "Çıxış:", new[] { "Check-out:", "Выезд:" } },
            { "Gecə:", new[] { "Nights:", "Ночей:" } },
            { "Xidmətlər:", new[] { "Services:", "Услуги:" } },
            { "Yoxdur", new[] { "None", "Нет" } },
            { "Status:", new[] { "Status:", "Статус:" } },
            { "Ödənilmiş məbləğ:", new[] { "Paid amount:", "Оплаченная сумма:" } },
            { "Ödəniş üsulu:", new[] { "Payment method:", "Способ оплаты:" } },
            { "Təşəkkür edirik!", new[] { "Thank you!", "Спасибо!" } },
            { "Qəbz yadda saxlanıldı:", new[] { "Receipt saved:", "Квитанция сохранена:" } },
            { "Fayl yazıla bilmədi:", new[] { "Could not write file:", "Не удалось записать файл:" } },

            // ---------- Mesajlar ----------
            { "Aktiv:", new[] { "Active:", "Активные:" } },
            { "Bu gün çıxış:", new[] { "Check-outs today:", "Выезд сегодня:" } },
            { "Checkout təsdiqi", new[] { "Checkout confirmation", "Подтверждение выселения" } },
            { "{0} (otaq {1}) çıxış etsin?\nOtaq boş sayılacaq.", new[] { "{0} (room {1}) check out?\nThe room will be marked as free.", "{0} (номер {1}) выселить?\nНомер будет освобождён." } },
            { "{0} çıxış etdi. Otaq {1} boşdur.", new[] { "{0} checked out. Room {1} is now free.", "{0} выехал. Номер {1} свободен." } },
            { "Checkout üçün əvvəlcə cədvəldən qonaq seçin.", new[] { "Select a guest from the table to check out.", "Выберите гостя в таблице для выселения." } },
            { "Bu qonaq artıq çıxış edib.", new[] { "This guest has already checked out.", "Этот гость уже выехал." } },
            { "Silmək üçün əvvəlcə cədvəldən qonaq seçin.", new[] { "Select a guest from the table to delete.", "Выберите гостя в таблице для удаления." } },
            { "{0} adlı qonağın qeydiyyatını silmək istədiyinizə əminsiniz?", new[] { "Are you sure you want to delete the registration of {0}?", "Вы уверены, что хотите удалить регистрацию гостя {0}?" } },
            { "Silmə təsdiqi", new[] { "Delete confirmation", "Подтверждение удаления" } },
            { "Qonaq qeydiyyatı silindi.", new[] { "Guest registration deleted.", "Регистрация гостя удалена." } },
            { "Ödəniş üçün əvvəlcə cədvəldən qonaq seçin.", new[] { "Select a guest from the table to make a payment.", "Выберите гостя в таблице для оплаты." } },
            { "Qəbz yaratmaq üçün əvvəlcə cədvəldən qonaq seçin.", new[] { "Select a guest from the table to create a receipt.", "Выберите гостя в таблице для создания квитанции." } },
            { "Ad ən azı 2 hərf olmalıdır.", new[] { "First name must be at least 2 characters.", "Имя должно содержать не менее 2 символов." } },
            { "Soyad ən azı 2 hərf olmalıdır.", new[] { "Last name must be at least 2 characters.", "Фамилия должна содержать не менее 2 символов." } },
            { "Telefon nömrəsi boş ola bilməz.", new[] { "Phone number cannot be empty.", "Номер телефона не может быть пустым." } },
            { "Telefon yalnız rəqəmlərdən ibarət olmalıdır. Format: 0XX-XXX-XX-XX", new[] { "Phone must contain digits only. Format: 0XX-XXX-XX-XX", "Телефон должен состоять только из цифр. Формат: 0XX-XXX-XX-XX" } },
            { "E-poçt ünvanı yanlışdır. Məs: ad@mail.com", new[] { "Invalid email address. Example: name@mail.com", "Неверный адрес эл. почты. Напр.: name@mail.com" } },
            { "FİN nömrəsi 7 simvol olmalıdır: yalnız böyük latın hərfləri və rəqəmlər. Məs: 5AB1CD2", new[] { "FIN code must be 7 characters: uppercase Latin letters and digits only. Example: 5AB1CD2", "Код FIN должен состоять из 7 символов: только заглавные латинские буквы и цифры. Напр.: 5AB1CD2" } },
            { "Giriş tarixi bu gündən əvvəl ola bilməz.", new[] { "Check-in date cannot be earlier than today.", "Дата заезда не может быть раньше сегодняшнего дня." } },
            { "Boş otaq seçin.", new[] { "Select an available room.", "Выберите свободный номер." } },
            { "Bu otağın tutumu {0} nəfərdir.", new[] { "This room's capacity is {0} guests.", "Вместимость этого номера — {0} гостей." } },
            { "Bu otaq seçilmiş tarixlərdə doludur.", new[] { "This room is occupied for the selected dates.", "Этот номер занят на выбранные даты." } },
            { "Zəhmət olmasa xanaları düzgün doldurun.", new[] { "Please fill in the fields correctly.", "Пожалуйста, заполните поля правильно." } },
            { "Qonaq qeydiyyatdan keçirildi: {0} (ID: {1})", new[] { "Guest registered: {0} (ID: {1})", "Гость зарегистрирован: {0} (ID: {1})" } },
            { "Əvvəlcə cədvəldən qonaq seçin.", new[] { "Select a guest from the table first.", "Сначала выберите гостя в таблице." } },
            { "Seçilmiş qonaq tapılmadı.", new[] { "Selected guest not found.", "Выбранный гость не найден." } },
            { "Qonağın məlumatları yeniləndi.", new[] { "Guest details updated.", "Данные гостя обновлены." } },
            { "Form təmizləndi.", new[] { "Form cleared.", "Форма очищена." } },
        };

        public static string T(string az)
        {
            if (string.IsNullOrEmpty(az)) return az ?? "";
            if (Cari == "az") return az;
            string[] ceviriler;
            if (!Luget.TryGetValue(az, out ceviriler)) return az;
            string netice = Cari == "en" ? ceviriler[0] : ceviriler[1];
            return string.IsNullOrEmpty(netice) ? az : netice;
        }

        public static string Status(string status)
        {
            return T(status);
        }

        // Grid sütun başlıqları üçün ayrıca tərcümə (məs. "Çıxış" naviqasiyada "Log out", cədvəldə "Check-out")
        private static string TBasliq(string az)
        {
            if (az == "Çıxış")
            {
                if (Cari == "en") return "Check-out";
                if (Cari == "ru") return "Выезд";
                return az;
            }
            return T(az);
        }

        public static string OdenisUsulu(string usul)
        {
            return string.IsNullOrEmpty(usul) ? T("Nağd") : T(usul);
        }

        public static string OtaqTipi(string tip)
        {
            if (string.IsNullOrEmpty(tip)) return "";
            string cevirme = T(tip);
            return cevirme == tip && Cari != "az" ? tip : cevirme;
        }

        // Status filtri üçün göstərilən siyahı və kanonik dəyərlər
        public static readonly string[] StatusKanonik = { "Hamısı", "Gözləyir", "Aktiv", "Çıxış etdi" };

        public static string[] StatusSiyahisi()
        {
            var netice = new string[StatusKanonik.Length];
            for (int i = 0; i < StatusKanonik.Length; i++) netice[i] = T(StatusKanonik[i]);
            return netice;
        }

        public static string StatusSecimden(int index)
        {
            if (index < 0 || index >= StatusKanonik.Length) return "Hamısı";
            return StatusKanonik[index];
        }

        // ---------- Mövcud idarəetmə elementlərinin avtomatik tərcüməsi ----------
        // Zəif istinadlar: bağlanmış formaların yaddaşda qalmasının qarşısını alır.
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, string> OrijinalText =
            new System.Runtime.CompilerServices.ConditionalWeakTable<object, string>();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Control, string> OrijinalPlaceholder =
            new System.Runtime.CompilerServices.ConditionalWeakTable<Control, string>();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<DataGridViewColumn, string> OrijinalHeader =
            new System.Runtime.CompilerServices.ConditionalWeakTable<DataGridViewColumn, string>();

        private static string OrijinalAl(System.Runtime.CompilerServices.ConditionalWeakTable<object, string> cedvel, object acar, string cariDeyer)
        {
            string orijinal;
            if (cedvel.TryGetValue(acar, out orijinal)) return orijinal;
            orijinal = cariDeyer ?? "";
            cedvel.Add(acar, orijinal);
            return orijinal;
        }

        private static void Cevir(Control c)
        {
            string orijinal = OrijinalAl(OrijinalText, c, c.Text);
            c.Text = T(orijinal);
        }

        private static void CevirItem(ToolStripItem it)
        {
            string orijinal = OrijinalAl(OrijinalText, it, it.Text);
            it.Text = T(orijinal);

            var acilan = it as ToolStripDropDownItem;
            if (acilan != null)
            {
                foreach (ToolStripItem alt in acilan.DropDownItems) CevirItem(alt);
            }
        }

        /// <summary>Formun bütün statik mətnlərini seçilmiş dilə çevirir.</summary>
        public static void TetbiqEt(Control kok)
        {
            if (kok == null) return;

            Cevir(kok);

            var tb = kok as TextBox;
            if (tb != null)
            {
                string orijinal;
                if (!OrijinalPlaceholder.TryGetValue(tb, out orijinal))
                {
                    orijinal = tb.PlaceholderText ?? "";
                    OrijinalPlaceholder.Add(tb, orijinal);
                }
                tb.PlaceholderText = T(orijinal);
            }

            var dgv = kok as DataGridView;
            if (dgv != null)
            {
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    string orijinal;
                    if (!OrijinalHeader.TryGetValue(col, out orijinal))
                    {
                        orijinal = col.HeaderText ?? "";
                        OrijinalHeader.Add(col, orijinal);
                    }
                    col.HeaderText = TBasliq(orijinal);
                }
            }

            var ts = kok as ToolStrip;
            if (ts != null)
            {
                foreach (ToolStripItem it in ts.Items) CevirItem(it);
            }

            foreach (Control c in kok.Controls) TetbiqEt(c);
        }
    }
}
