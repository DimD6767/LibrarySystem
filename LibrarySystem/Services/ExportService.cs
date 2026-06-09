using System.Data;
using LibrarySystem.Controllers;
using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    /// <summary>
    /// Формирует наборы данных (DataTable) для отчётов и сохраняет их в файл
    /// через фабрику отчётов <see cref="ReportFactory"/>.
    /// </summary>
    public class ExportService
    {
        private readonly BookController _books;
        private readonly ReaderController _readers;
        private readonly LoanController _loans;

        public ExportService(BookController books, ReaderController readers, LoanController loans)
        {
            _books = books;
            _readers = readers;
            _loans = loans;
        }

        public DataTable BuildBooksTable()
        {
            var table = NewTable("ID", "Название", "Автор", "ISBN", "Год", "Жанр", "Всего", "Доступно", "Статус");
            foreach (var b in _books.Books)
                table.Rows.Add(b.Id, b.Title, b.Author, b.ISBN, b.Year, b.Genre,
                    b.TotalCopies, b.AvailableCopies, b.Status);
            return table;
        }

        public DataTable BuildReadersTable()
        {
            var table = NewTable("ID", "ФИО", "Телефон", "Email", "Дата регистрации", "Задолженность", "Активен");
            foreach (var r in _readers.Readers)
                table.Rows.Add(r.Id, r.FullName, r.Phone, r.Email,
                    r.RegistrationDate.ToString("dd.MM.yyyy"), r.TotalDebt.ToString("0.00"),
                    r.IsActive ? "да" : "нет");
            return table;
        }

        public DataTable BuildLoansTable()
        {
            var table = NewTable("ID", "Книга", "Читатель", "Дата выдачи", "Срок возврата", "Возвращена", "Штраф");
            foreach (var l in _loans.Loans)
                table.Rows.Add(l.Id, l.BookTitle, l.ReaderName,
                    l.LoanDate.ToString("dd.MM.yyyy"), l.DueDate.ToString("dd.MM.yyyy"),
                    l.IsReturned ? "да" : "нет", l.Fine.ToString("0.00"));
            return table;
        }

        public void Export(DataTable data, string format, string filePath, string title)
        {
            var report = ReportFactory.CreateReport(format);
            report.Generate(data, filePath, title);
            Logger.LogInfo($"Сформирован отчёт «{title}» в формате {format}: {filePath}");
        }

        private static DataTable NewTable(params string[] columns)
        {
            var table = new DataTable();
            foreach (var name in columns) table.Columns.Add(name);
            return table;
        }
    }
}
