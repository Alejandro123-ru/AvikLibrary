using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Core.Models;

namespace AvikLibrary.Api.v1.dto.BookCopy
{
    public class GetBookCopyResponse
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int InventoryNumber { get; set; }
        public BookCopyStatus Status { get; set; }
        public BookCopyCondition PhysicalCondition { get; set; }
        public DateTime CreatedAt { get; set; }
        public GetBookResponse? Book { get; set; }
    }

    public class GetBookCopiesResponse
    {
        public List<GetBookCopyResponse> Copies { get; set; } = new();
    }
}
