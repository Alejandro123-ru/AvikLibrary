namespace AvikLibrary.Core.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Isbn { get; set; } = null!; // мировой идентификатор книги
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int AuthorId { get; set; }
        public string Publisher { get; set; } = null!;
        public int PublishYear { get; set; } //год публикации книги
        public string UbcBkb { get; set; } = null!; //группа книги
        public DateTime CreatedAt { get; set; }

        public virtual Author Author { get; set; } = null!;
    }
}
