using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    /// <summary>
    /// Сервис хранения данных. Отвечает за сериализацию и десериализацию
    /// коллекций предметной области в JSON-файлы каталога Data.
    /// </summary>
    public class DataService
    {
        private readonly string _dataDir;
        private readonly JsonSerializerOptions _options;

        public DataService()
        {
            _dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(_dataDir);

            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        private string PathFor(string name) => Path.Combine(_dataDir, name);

        public bool HasData() => File.Exists(PathFor("books.json"));

        // ----- Книги -----
        public List<Book> LoadBooks() => Load<Book>("books.json");
        public void SaveBooks(List<Book> books) => Save("books.json", books);

        // ----- Читатели -----
        public List<Reader> LoadReaders() => Load<Reader>("readers.json");
        public void SaveReaders(List<Reader> readers) => Save("readers.json", readers);

        // ----- Выдачи -----
        public List<Loan> LoadLoans() => Load<Loan>("loans.json");
        public void SaveLoans(List<Loan> loans) => Save("loans.json", loans);

        // ----- Пользователи -----
        public List<User> LoadUsers() => Load<User>("users.json");
        public void SaveUsers(List<User> users) => Save("users.json", users);

        private List<T> Load<T>(string fileName)
        {
            var path = PathFor(fileName);
            if (!File.Exists(path)) return new List<T>();

            try
            {
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<T>>(json, _options) ?? new List<T>();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка чтения {fileName}", ex);
                return new List<T>();
            }
        }

        private void Save<T>(string fileName, List<T> items)
        {
            try
            {
                var json = JsonSerializer.Serialize(items, _options);
                File.WriteAllText(PathFor(fileName), json);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка записи {fileName}", ex);
            }
        }

            
        public void InitializeSampleData()
        {
            var books = new List<Book>
            {
                new Book { Id = 1, Title = "Война и мир", Author = "Лев Толстой", ISBN = "978-5-17-118890-9", Year = 1869, Genre = Genre.Fiction, Publisher = "АСТ", Pages = 1300, Description = "Роман-эпопея Льва Толстого.", Status = BookStatus.Available, TotalCopies = 5, AvailableCopies = 3, AddedDate = DateTime.Now.AddYears(-2) },
                new Book { Id = 2, Title = "Преступление и наказание", Author = "Фёдор Достоевский", ISBN = "978-5-17-118891-6", Year = 1866, Genre = Genre.Fiction, Publisher = "Азбука", Pages = 672, Description = "Социально-психологический роман.", Status = BookStatus.Available, TotalCopies = 4, AvailableCopies = 2, AddedDate = DateTime.Now.AddYears(-1) },
                new Book { Id = 3, Title = "Чистый код", Author = "Роберт Мартин", ISBN = "978-5-4461-0960-0", Year = 2008, Genre = Genre.Technology, Publisher = "Питер", Pages = 464, Description = "Создание, анализ и рефакторинг кода.", Status = BookStatus.Available, TotalCopies = 3, AvailableCopies = 3, AddedDate = DateTime.Now.AddMonths(-8) },
                new Book { Id = 4, Title = "Краткая история времени", Author = "Стивен Хокинг", ISBN = "978-5-17-093503-1", Year = 1988, Genre = Genre.Science, Publisher = "АСТ", Pages = 232, Description = "Популярное изложение космологии.", Status = BookStatus.Available, TotalCopies = 2, AvailableCopies = 1, AddedDate = DateTime.Now.AddMonths(-5) },
                new Book { Id = 5, Title = "Алгоритмы. Построение и анализ", Author = "Томас Кормен", ISBN = "978-5-8459-2016-4", Year = 2009, Genre = Genre.Technology, Publisher = "Вильямс", Pages = 1296, Description = "Классический учебник по алгоритмам.", Status = BookStatus.Available, TotalCopies = 4, AvailableCopies = 4, AddedDate = DateTime.Now.AddMonths(-3) }
            };

            var readers = new List<Reader>
            {
                new Reader { Id = 1, LastName = "Иванов", FirstName = "Иван", MiddleName = "Иванович", BirthDate = new DateTime(1998, 5, 12), Phone = "+7 (900) 111-22-33", Email = "ivanov@example.com", Address = "г. Елец, ул. Ленина, д. 1", PassportNumber = "4210 123456", RegistrationDate = DateTime.Now.AddMonths(-10), IsActive = true, TotalDebt = 0 },
                new Reader { Id = 2, LastName = "Петрова", FirstName = "Мария", MiddleName = "Сергеевна", BirthDate = new DateTime(2001, 9, 3), Phone = "+7 (900) 222-33-44", Email = "petrova@example.com", Address = "г. Елец, ул. Мира, д. 15", PassportNumber = "4211 654321", RegistrationDate = DateTime.Now.AddMonths(-6), IsActive = true, TotalDebt = 0 },
                new Reader { Id = 3, LastName = "Сидоров", FirstName = "Алексей", MiddleName = "Павлович", BirthDate = new DateTime(1995, 1, 20), Phone = "+7 (900) 333-44-55", Email = "sidorov@example.com", Address = "г. Елец, ул. Коммунаров, д. 7", PassportNumber = "4209 112233", RegistrationDate = DateTime.Now.AddMonths(-3), IsActive = true, TotalDebt = 0 }
            };

            var loans = new List<Loan>
            {
                new Loan { Id = 1, BookId = 1, ReaderId = 1, BookTitle = "Война и мир", ReaderName = "Иванов Иван Иванович", LoanDate = DateTime.Today.AddDays(-20), DueDate = DateTime.Today.AddDays(-6), IsReturned = false, Fine = 0 },
                new Loan { Id = 2, BookId = 4, ReaderId = 2, BookTitle = "Краткая история времени", ReaderName = "Петрова Мария Сергеевна", LoanDate = DateTime.Today.AddDays(-5), DueDate = DateTime.Today.AddDays(9), IsReturned = false, Fine = 0 }
            };

            var users = new List<User>
            {
                new User { Id = 1, Login = "admin", PasswordHash = AuthService.HashPassword("admin"), Role = UserRole.Admin, CreatedAt = DateTime.Now },
                new User { Id = 2, Login = "librarian", PasswordHash = AuthService.HashPassword("123456"), Role = UserRole.Librarian, CreatedAt = DateTime.Now }
            };

            SaveBooks(books);
            SaveReaders(readers);
            SaveLoans(loans);
            SaveUsers(users);
            Logger.LogInfo("Демонстрационные данные инициализированы.");
        }
    }
}
