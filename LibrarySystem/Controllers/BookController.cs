using System.ComponentModel;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    /// <summary>
    /// Контроллер каталога книг. Реализует CRUD-операции и выступает субъектом
    /// в паттерне «Наблюдатель»: уведомляет представление через события.
    /// </summary>
    public class BookController
    {
        private readonly BindingList<Book> _books = new();
        private readonly DataService _dataService;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public BookController(DataService dataService)
        {
            _dataService = dataService;
            LoadData();
        }

        public BindingList<Book> Books => _books;

        private void LoadData()
        {
            var loaded = _dataService.LoadBooks();
            _books.Clear();
            foreach (var book in loaded) _books.Add(book);
            _nextId = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;
        }

        public void AddBook(Book book)
        {
            book.Id = _nextId++;
            book.AddedDate = DateTime.Now;
            _books.Add(book);
            Save();
            OnStatusChanged($"Добавлена книга: {book.Title}");
            OnDataChanged();
        }

        public void UpdateBook(Book book)
        {
            var index = _books.ToList().FindIndex(b => b.Id == book.Id);
            if (index >= 0)
            {
                _books[index] = book;
                Save();
                OnStatusChanged($"Обновлена книга: {book.Title}");
                OnDataChanged();
            }
        }

        public void DeleteBook(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _books.Remove(book);
                Save();
                OnStatusChanged($"Удалена книга: {book.Title}");
                OnDataChanged();
            }
        }

        public Book GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public List<Book> SearchBooks(string searchText, Genre? genre = null, bool? availableOnly = null)
        {
            var context = new BookFilterContext();
            if (!string.IsNullOrWhiteSpace(searchText)) context.AddFilter(new SearchTextFilter(searchText));
            if (genre.HasValue) context.AddFilter(new GenreFilter(genre.Value));
            if (availableOnly == true) context.AddFilter(new AvailabilityFilter());
            return context.ApplyFilters(_books).ToList();
        }

        public bool CanLoanBook(int bookId) => GetById(bookId)?.AvailableCopies > 0;

        public void LoanBook(int bookId)
        {
            var book = GetById(bookId);
            if (book != null && book.AvailableCopies > 0)
            {
                book.AvailableCopies--;
                if (book.AvailableCopies == 0) book.Status = BookStatus.Loaned;
                Save();
                OnDataChanged();
            }
        }

        public void ReturnBook(int bookId)
        {
            var book = GetById(bookId);
            if (book != null)
            {
                book.AvailableCopies = Math.Min(book.AvailableCopies + 1, book.TotalCopies);
                if (book.AvailableCopies > 0) book.Status = BookStatus.Available;
                Save();
                OnDataChanged();
            }
        }

        /// <summary>Полностью заменяет коллекцию (используется при отмене/повторе операций).</summary>
        public void ReplaceAll(IEnumerable<Book> books)
        {
            _books.Clear();
            foreach (var book in books) _books.Add(book);
            _nextId = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        private void Save() => _dataService.SaveBooks(_books.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
