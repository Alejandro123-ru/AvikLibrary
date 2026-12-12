namespace AvikLibrary.Api.v1.dto.Book
{

    public class GetBooksResponse
    {
        public List<GetBookResponse> Books { get; set; } = new List<GetBookResponse>();
    }


    public class GetBookResponse
    {
        public string Isbn { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string AuthorName { get; set; } = null!;
        public string Publisher { get; set; } = null!;
        public int PublishYear { get; set; }
        public string Ubc { get; set; } = null!;
    }

    public class GetBooksRequest
    {
        public int page;
        public int pageSize;
    }
}
