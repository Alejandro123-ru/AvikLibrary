namespace AvikLibrary.Api.v1.dto.Reader
{
    public class CreateReader
    {
        public string TicketNumber { get; set; } = string.Empty; // личный номер читателя
        public string FullName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // student / teacher
        public int? GroupId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}
