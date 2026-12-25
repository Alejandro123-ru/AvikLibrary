namespace AvikLibrary.Api.v1.dto.Book
{
    public class GetBookResponse
    {
        public int Id { get; set; }
        public string Isbn { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string AuthorName { get; set; } = null!;
        public string Publisher { get; set; } = null!;
        public int PublishYear { get; set; }
        public string Ubc { get; set; } = null!;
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
