namespace AvikLibrary.Core.Models
{
    public enum BookCopyStatus
    {
        Available = 1,   // В хранилище (доступна)
        Reserved = 2,    // Забронирована (временное резервирование)
        Loaned = 3,      // Выдана
        Lost = 4,
        WrittenOff = 5
    }

    public enum UserRole
    {
        Librarian = 0,
        Student = 1,
        Teacher = 2
    }

    public enum BookCopyCondition
    {
        New = 0,      // Новая
        Good = 1,     // Хорошее
        Poor = 2      // Плохое
    }
}
