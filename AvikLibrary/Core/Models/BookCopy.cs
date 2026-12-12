namespace AvikLibrary.Core.Models
{
    public class BookCopy
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int InventoryNumber { get; set; }
        public BookCopyStatus Status { get; set; } //состояние книги
        public DateTime CreatedAt { get; set; }

        public Book Book { get; set; }
    }
}
