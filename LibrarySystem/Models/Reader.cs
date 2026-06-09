using System.Text.Json.Serialization;

namespace LibrarySystem.Models
{
    /// <summary>Читатель библиотеки.</summary>
    public class Reader
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PassportNumber { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; } = true;
        public decimal TotalDebt { get; set; }

        [JsonIgnore]
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        [JsonIgnore]
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        public Reader Clone() => (Reader)MemberwiseClone();

        public override string ToString() => FullName;
    }
}
