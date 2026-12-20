namespace AvikLibrary.Core.Models
{
    public class BookReservation
    {
        public int Id { get; set; }
        public int CopyId { get; set; } // Экземпляр книги
        public int ReaderId { get; set; } // Читатель, сделавший бронь
        public DateTime ReservedAt { get; set; } // Дата и время бронирования
        public DateTime ExpiresAt { get; set; } // Дата истечения (ReservedAt + 3 дня)
        public bool IsPickedUp { get; set; } // Забрана ли книга из библиотеки
        public bool IsCancelled { get; set; } // Отменена ли бронь

        public virtual BookCopy Copy { get; set; } = null!;
        public virtual Reader Reader { get; set; } = null!;
    }
}
