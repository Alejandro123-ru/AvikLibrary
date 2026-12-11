namespace AvikLibrary.Core.Models
{
    public class BookCopy
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int InventoryNumber { get; set; }
        public string Status { get; set; } //состояние книги (своими словами)
        public DateTime CreatedAt { get; set; }

        public Book Book { get; set; }
    }
}
