namespace AvikLibrary.Api.v1.dto.BookCopy
{
    public class UpdateBookCopyStatus
    {
        public string Status { get; set; } = string.Empty; // available / loaned / lost / written_off
    }
}
