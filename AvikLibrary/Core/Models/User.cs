namespace AvikLibrary.Core.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = null!;//Email
        public string PasswordHash { get; set; } = null!;
        public string FirstName { get; set; } = null!;//имя
        public string LastName { get; set; } = null!;//фамилия
        public string? MiddleName { get; set; } //отчество
        public UserRole Role { get; set; } //0-библиотекарь, 1-студент, 2-преподаватель
        public int? ReaderId { get; set; } //формуляр

        public Reader? Reader { get; set; }
    }
}
