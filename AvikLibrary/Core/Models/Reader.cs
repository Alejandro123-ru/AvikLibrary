namespace AvikLibrary.Core.Models
{
    public class Reader
    {
        public int Id { get; set; }
        public string TicketNumber { get; set; } //личный номер читателя
        public string FullName { get; set; }
        public int GroupId { get; set; }
        public string? Phone { get; set; }
        public string Email { get; set; }
        public DateTime RegisteredAt { get; set; }
        public bool IsActive { get; set; }

        public virtual Group Group { get; set; } = null!;
    }
}
