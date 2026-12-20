namespace AvikLibrary.Core.Models
{
    public class Reader
    {
        public int Id { get; set; }
        public string TicketNumber { get; set; } = null!; //личный номер читателя
        public string FullName { get; set; } = null!;
        public string Category { get; set; } = string.Empty; // student / teacher
        public int GroupId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime RegisteredAt { get; set; }
        public bool IsActive { get; set; }
        public int ReservationCount { get; set; } // Количество активных броней (макс 4)

        public virtual Group Group { get; set; } = null!;
    }
}
