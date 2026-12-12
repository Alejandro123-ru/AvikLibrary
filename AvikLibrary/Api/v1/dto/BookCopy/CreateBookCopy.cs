namespace AvikLibrary.Api.v1.dto.BookCopy
{
    public class CreateBookCopy
    {
        public int BookId { get; set; }
        public int InventoryNumber { get; set; }
        public string Status { get; set; } = "available"; // available / loaned / lost / written_off
    }
}
