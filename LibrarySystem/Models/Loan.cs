using System.Text.Json.Serialization;

namespace LibrarySystem.Models
{
   
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal Fine { get; set; }
        public bool IsReturned { get; set; }
        public string Notes { get; set; } = string.Empty;

        
        public string BookTitle { get; set; } = string.Empty;
        public string ReaderName { get; set; } = string.Empty;

        [JsonIgnore]
        public bool IsOverdue => !IsReturned && DateTime.Today > DueDate;

        [JsonIgnore]
        public int DaysOverdue => IsOverdue ? (DateTime.Today - DueDate).Days : 0;

      
        public decimal CalculateFine()
        {
            if (IsReturned) return Fine;
            if (!IsOverdue) return 0;
            return DaysOverdue * 10m;
        }

        public Loan Clone() => (Loan)MemberwiseClone();
    }
}
