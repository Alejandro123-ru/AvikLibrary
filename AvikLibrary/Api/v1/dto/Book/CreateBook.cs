namespace AvikLibrary.Api.v1.dto.Book
{
    public class CreateBook
    {
        public string Isbn { get; set; } = string.Empty; // мировой идентификатор книги
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? AuthorId { get; set; } // ID существующего автора (опционально, если передан AuthorName)
        public string? AuthorName { get; set; } // Имя нового автора, если не из БД
        public string Publisher { get; set; } = string.Empty;
        public int PublishYear { get; set; } // год публикации книги
        public string? UbcBkb { get; set; } // УДК / ББК
        public int Quantity { get; set; } = 1; // количество экземпляров (минимум 1)
        public string PhysicalCondition { get; set; } = "Good"; // Физическое состояние: New / Good / Poor
    }
}
