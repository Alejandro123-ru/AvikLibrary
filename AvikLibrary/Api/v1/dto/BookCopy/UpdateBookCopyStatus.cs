using AvikLibrary.Core.Models;

namespace AvikLibrary.Api.v1.dto.BookCopy
{
    public class UpdateBookCopyStatus
    {
        public BookCopyStatus Status { get; set; } = BookCopyStatus.Available;
    }
}
