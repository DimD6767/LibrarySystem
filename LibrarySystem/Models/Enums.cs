namespace LibrarySystem.Models
{
    /// <summary>Состояние экземпляра книги в фонде библиотеки.</summary>
    public enum BookStatus
    {
        Available,
        Loaned,
        Reserved,
        Lost
    }

    /// <summary>Жанр книги.</summary>
    public enum Genre
    {
        Fiction,
        Science,
        History,
        Technology,
        Art,
        Children,
        Other
    }

    /// <summary>Роль пользователя системы.</summary>
    public enum UserRole
    {
        Admin,
        Librarian,
        Reader
    }
}
