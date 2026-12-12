namespace AvikLibrary.Api.v1.dto.Reader
{
    public class GetReaderResponse
    {
        public int Id { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int? GroupId { get; set; }
        public string? GroupName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime RegisteredAt { get; set; }
        public bool IsActive { get; set; }
    }

    public class GetReadersResponse
    {
        public List<GetReaderResponse> Readers { get; set; } = new();
    }
}
