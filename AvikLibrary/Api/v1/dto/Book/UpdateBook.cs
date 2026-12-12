namespace AvikLibrary.Api.v1.dto.Book
{
    public class UpdateBook
    {
        public string Isbn { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int AuthorId { get; set; }
        public string Publisher { get; set; } = null!;
        public int PublishYear { get; set; }
        public string? UbcBkb { get; set; }
    }
}
