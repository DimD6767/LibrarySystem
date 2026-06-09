using LibrarySystem.Models;

namespace LibrarySystem.Services
{
   
    public interface IBookFilter
    {
        IEnumerable<Book> Filter(IEnumerable<Book> books);
        string Description { get; }
    }

    
    public class SearchTextFilter : IBookFilter
    {
        private readonly string _text;
        public SearchTextFilter(string text) => _text = (text ?? string.Empty).ToLowerInvariant();

        public IEnumerable<Book> Filter(IEnumerable<Book> books)
        {
            if (string.IsNullOrWhiteSpace(_text)) return books;
            return books.Where(b =>
                b.Title.ToLowerInvariant().Contains(_text) ||
                b.Author.ToLowerInvariant().Contains(_text) ||
                b.ISBN.Contains(_text));
        }

        public string Description => $"Поиск: \"{_text}\"";
    }

    
    public class GenreFilter : IBookFilter
    {
        private readonly Genre _genre;
        public GenreFilter(Genre genre) => _genre = genre;

        public IEnumerable<Book> Filter(IEnumerable<Book> books) => books.Where(b => b.Genre == _genre);

        public string Description => $"Жанр: {_genre}";
    }

  
    public class AvailabilityFilter : IBookFilter
    {
        public IEnumerable<Book> Filter(IEnumerable<Book> books) => books.Where(b => b.IsAvailable);
        public string Description => "Только доступные";
    }

   
    public class BookFilterContext
    {
        private readonly List<IBookFilter> _filters = new();

        public void AddFilter(IBookFilter filter) => _filters.Add(filter);

        public void ClearFilters() => _filters.Clear();

        public IEnumerable<Book> ApplyFilters(IEnumerable<Book> books)
        {
            var result = books;
            foreach (var filter in _filters)
                result = filter.Filter(result);
            return result;
        }

        public string GetFilterDescription()
            => _filters.Count == 0 ? "Без фильтров" : string.Join(" + ", _filters.Select(f => f.Description));
    }
}
