namespace AvikLibrary.Core.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Isbn { get; set; } // мировой идентификатор книги
        public string Title { get; set; }
        public string Description { get; set; }
        public int AuthorId { get; set; }
        public string Publisher { get; set; }
        public int PublishYear { get; set; } //год публикации книги
        public string UbcBkb { get; set; } //группа книги
        public DateTime CreatedAt { get; set; }

        public virtual Author Author { get; set; }
    }
}
