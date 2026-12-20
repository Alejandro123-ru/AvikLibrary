namespace AvikLibrary.Core.Models
{
    public class BookReplenishmentRequest
    {
        public int Id { get; set; }
        public int TeacherId { get; set; } // Преподаватель, создавший заявку (ссылка на Users)
        public string Title { get; set; } = null!; // Заголовок заявки (обязательный)
        public string? Message { get; set; } // Сообщение (может быть пустым)
        public DateTime CreatedAt { get; set; } // Дата создания заявки
        public bool IsReviewed { get; set; } // Рассмотрена ли заявка

        public virtual User Teacher { get; set; } = null!;
    }
}
