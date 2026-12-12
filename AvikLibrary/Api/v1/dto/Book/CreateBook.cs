namespace AvikLibrary.Api.v1.dto.Book
{
    public class CreateBook
    {
        public string Isbn { get; set; } = string.Empty; // мировой идентификатор книги
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public int PublishYear { get; set; } // год публикации книги
        public string? UbcBkb { get; set; } // УДК / ББК
        public decimal FinePerDay { get; set; } // штраф за день просрочки
    }
}
