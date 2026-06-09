using System.ComponentModel;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    /// <summary>
    /// Контроллер выдачи книг. Координирует работу контроллеров книг и читателей:
    /// при выдаче уменьшает число доступных экземпляров, при возврате — начисляет штраф.
    /// </summary>
    public class LoanController
    {
        private readonly BindingList<Loan> _loans = new();
        private readonly DataService _dataService;
        private readonly BookController _bookController;
        private readonly ReaderController _readerController;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public LoanController(DataService dataService, BookController bookController, ReaderController readerController)
        {
            _dataService = dataService;
            _bookController = bookController;
            _readerController = readerController;
            LoadData();
        }

        public BindingList<Loan> Loans => _loans;

        private void LoadData()
        {
            var loaded = _dataService.LoadLoans();
            _loans.Clear();
            foreach (var loan in loaded) _loans.Add(loan);
            _nextId = _loans.Any() ? _loans.Max(l => l.Id) + 1 : 1;
        }

        public bool IssueBook(int bookId, int readerId, int days = 14)
        {
            var book = _bookController.GetById(bookId);
            var reader = _readerController.GetById(readerId);
            if (book == null || reader == null) return false;
            if (!_bookController.CanLoanBook(bookId))
            {
                OnStatusChanged($"Книга «{book.Title}» недоступна для выдачи.");
                return false;
            }

            var loan = new Loan
            {
                Id = _nextId++,
                BookId = bookId,
                ReaderId = readerId,
                BookTitle = book.Title,
                ReaderName = reader.FullName,
                LoanDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(days),
                IsReturned = false
            };
            _loans.Add(loan);
            _bookController.LoanBook(bookId);
            Save();
            OnStatusChanged($"Книга «{book.Title}» выдана читателю {reader.FullName}.");
            OnDataChanged();
            return true;
        }

        public void ReturnBook(int loanId)
        {
            var loan = _loans.FirstOrDefault(l => l.Id == loanId);
            if (loan == null || loan.IsReturned) return;

            loan.ReturnDate = DateTime.Today;
            loan.Fine = loan.CalculateFine();
            loan.IsReturned = true;
            _bookController.ReturnBook(loan.BookId);

            if (loan.Fine > 0)
            {
                var reader = _readerController.GetById(loan.ReaderId);
                if (reader != null)
                {
                    reader.TotalDebt += loan.Fine;
                    _readerController.UpdateReader(reader);
                }
            }

            Save();
            OnStatusChanged($"Книга «{loan.BookTitle}» возвращена. Штраф: {loan.Fine:C}.");
            OnDataChanged();
        }

        public List<Loan> GetOverdueLoans() => _loans.Where(l => l.IsOverdue).ToList();

        public void ReplaceAll(IEnumerable<Loan> loans)
        {
            _loans.Clear();
            foreach (var loan in loans) _loans.Add(loan);
            _nextId = _loans.Any() ? _loans.Max(l => l.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        private void Save() => _dataService.SaveLoans(_loans.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
