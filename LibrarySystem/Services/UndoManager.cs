using LibrarySystem.Controllers;
using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    /// <summary>
    /// Паттерн «Снимок» (Memento). Хранит копию состояния каталога, читателей
    /// и выдач на определённый момент времени.
    /// </summary>
    public class LibraryMemento
    {
        public List<Book> Books { get; }
        public List<Reader> Readers { get; }
        public List<Loan> Loans { get; }
        public DateTime Timestamp { get; }

        public LibraryMemento(IEnumerable<Book> books, IEnumerable<Reader> readers, IEnumerable<Loan> loans)
        {
            Books = books.Select(b => b.Clone()).ToList();
            Readers = readers.Select(r => r.Clone()).ToList();
            Loans = loans.Select(l => l.Clone()).ToList();
            Timestamp = DateTime.Now;
        }
    }

    /// <summary>Originator: создаёт и восстанавливает снимок состояния по контроллерам.</summary>
    public class LibraryState
    {
        private readonly BookController _books;
        private readonly ReaderController _readers;
        private readonly LoanController _loans;

        public LibraryState(BookController books, ReaderController readers, LoanController loans)
        {
            _books = books;
            _readers = readers;
            _loans = loans;
        }

        public LibraryMemento Save() => new(_books.Books, _readers.Readers, _loans.Loans);

        public void Restore(LibraryMemento memento)
        {
            _books.ReplaceAll(memento.Books);
            _readers.ReplaceAll(memento.Readers);
            _loans.ReplaceAll(memento.Loans);
        }
    }

    /// <summary>Caretaker: управляет историей снимков для операций отмены и повтора.</summary>
    public class UndoManager
    {
        private Stack<LibraryMemento> _undo = new();
        private readonly Stack<LibraryMemento> _redo = new();
        private readonly LibraryState _state;
        private const int MaxHistory = 50;

        public UndoManager(LibraryState state) => _state = state;

        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;

        /// <summary>Сохраняет текущее состояние перед изменением данных.</summary>
        public void SaveState()
        {
            _undo.Push(_state.Save());
            _redo.Clear();

            if (_undo.Count > MaxHistory)
            {
                var list = _undo.ToList();
                list.RemoveAt(list.Count - 1);
                list.Reverse();
                _undo = new Stack<LibraryMemento>(list);
            }
        }

        public bool Undo()
        {
            if (_undo.Count == 0) return false;
            _redo.Push(_state.Save());
            _state.Restore(_undo.Pop());
            return true;
        }

        public bool Redo()
        {
            if (_redo.Count == 0) return false;
            _undo.Push(_state.Save());
            _state.Restore(_redo.Pop());
            return true;
        }
    }
}
