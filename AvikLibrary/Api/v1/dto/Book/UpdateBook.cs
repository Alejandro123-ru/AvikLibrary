namespace AvikLibrary.Api.v1.dto.Book
{
    public class UpdateBook
    {
        public string Isbn { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public int PublishYear { get; set; }
        public string? UbcBkb { get; set; }
        public decimal FinePerDay { get; set; }
    }
}
