namespace AvikLibrary.Api.v1.dto.BookCopy
{
    public class GetBookCopyResponse
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int InventoryNumber { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public GetBookResponse? Book { get; set; }
    }

    public class GetBookCopiesResponse
    {
        public List<GetBookCopyResponse> Copies { get; set; } = new();
    }
}
