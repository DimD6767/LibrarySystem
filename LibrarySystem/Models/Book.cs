using System.Text.Json.Serialization;

namespace LibrarySystem.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int Year { get; set; }
        public Genre Genre { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public int Pages { get; set; }
        public string Description { get; set; } = string.Empty;
        public BookStatus Status { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public DateTime AddedDate { get; set; }

        [JsonIgnore]
        public bool IsAvailable => AvailableCopies > 0;

        public Book Clone() => (Book)MemberwiseClone();

        public override string ToString() => $"{Title} — {Author}";
    }
}
