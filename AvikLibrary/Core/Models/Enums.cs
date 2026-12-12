namespace AvikLibrary.Core.Models
{
    public enum BookCopyStatus
    {
        Available = 1,
        Loaned = 2,
        Lost = 3,
        WrittenOff = 4
    }

    public enum UserRole
    {
        Librarian = 0,
        Student = 1,
        Teacher = 2
    }
}
