namespace AvikLibrary.Api.v1.dto.Book
{
    public class GetBookResponse
    {
        public int Id { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public int PublishYear { get; set; }
        public string? UdcBkb { get; set; }
        public decimal FinePerDay { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class GetBooksResponse
    {
        public List<GetBookResponse> Books { get; set; } = new();
    }

    public class GetBooksRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Sort { get; set; }
        public string? Search { get; set; }
    }
}
