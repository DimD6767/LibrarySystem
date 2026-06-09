using System.Text.RegularExpressions;
using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    /// <summary>Проверка корректности данных моделей перед сохранением.</summary>
    public static class ValidationService
    {
        public static List<string> ValidateBook(Book book)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(book.Title))
                errors.Add("Не указано название книги.");
            if (string.IsNullOrWhiteSpace(book.Author))
                errors.Add("Не указан автор книги.");
            if (book.Year < 1 || book.Year > DateTime.Today.Year + 1)
                errors.Add("Некорректный год издания.");
            if (book.TotalCopies < 0)
                errors.Add("Количество экземпляров не может быть отрицательным.");
            if (book.AvailableCopies < 0 || book.AvailableCopies > book.TotalCopies)
                errors.Add("Доступных экземпляров не может быть больше общего количества.");
            return errors;
        }

        public static List<string> ValidateReader(Reader reader)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(reader.LastName))
                errors.Add("Не указана фамилия читателя.");
            if (string.IsNullOrWhiteSpace(reader.FirstName))
                errors.Add("Не указано имя читателя.");
            if (!string.IsNullOrWhiteSpace(reader.Email) && !IsValidEmail(reader.Email))
                errors.Add("Некорректный адрес электронной почты.");
            return errors;
        }

        public static bool IsValidEmail(string email)
            => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}
