using AvikLibrary.Core.Models;

namespace AvikLibrary.Api.v1.dto.Book
{
    public class CreateBook
    {
        public string Isbn { get; set; } // мировой идентификатор книги
        public string Title { get; set; }
        public string Description { get; set; }
        public int AuthorId { get; set; }
        public string Publisher { get; set; }
        public int PublishYear { get; set; } //год публикации книги
        public string UbcBkb { get; set; } //группа книги
    }
}
