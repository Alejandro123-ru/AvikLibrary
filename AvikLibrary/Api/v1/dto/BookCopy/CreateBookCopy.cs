using AvikLibrary.Core.Models;

namespace AvikLibrary.Api.v1.dto.BookCopy
{
    public class CreateBookCopy
    {
        public int BookId { get; set; }
        public int InventoryNumber { get; set; }
        public BookCopyStatus Status { get; set; } = BookCopyStatus.Available;
    }
}
