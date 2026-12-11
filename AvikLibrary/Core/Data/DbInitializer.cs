using AvikLibrary.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AvikLibrary.Core.Data
{
    public class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            context.Database.ExecuteSqlRaw($"DELETE FROM `Authors`;");
            context.Database.ExecuteSqlRaw($"DELETE FROM `Disciplines`;");
            context.Database.ExecuteSqlRaw($"DELETE FROM `Books`;");
            context.Database.ExecuteSqlRaw($"DELETE FROM `BookDisciplines`;");
            context.Database.ExecuteSqlRaw($"DELETE FROM `BookCopies`;");
            context.Database.ExecuteSqlRaw($"DELETE FROM `Groups`;");
            context.Database.ExecuteSqlRaw($"DELETE FROM `Loans`;"); 
            context.Database.ExecuteSqlRaw($"DELETE FROM `Readers`;");
            context.Database.ExecuteSqlRaw($"DELETE FROM `Users`;");
            

            var authors = new[]
            {
                new Author { FullName = "Лев Толстой - 'Вместо тысячи слов две тысячи слов'" },
                new Author { FullName = "Фёдор Достоевский" },
                new Author { FullName = "Антон Чехов" },
                new Author { FullName = "Александр Пушкин" },
                new Author { FullName = "Михаил Булгаков" },
                new Author { FullName = "Роберт Мартин" },
                new Author { FullName = "Эндрю Хант" },
                new Author { FullName = "Дэвид Томас" },
            };
            context.Authors.AddRange(authors);
            context.SaveChanges();

            // ---------- Дисциплины ----------
            var disciplines = new[]
            {
                new Discipline { Name = "Программирование", Speciality = "09.02.07 Информационные системы" },
                new Discipline { Name = "Базы данных", Speciality = "09.02.07 Информационные системы" },
                new Discipline { Name = "Литература", Speciality = "42.02.01 Реклама" },
                new Discipline { Name = "Алгоритмы и структуры данных", Speciality = "09.02.07 Информационные системы" },
                new Discipline { Name = "Веб-разработка", Speciality = "09.02.07 Информационные системы" },
            };
            context.Disciplines.AddRange(disciplines);
            context.SaveChanges();

            // ---------- Книги ----------
            var books = new[]
            {
                new Book
                {
                    Isbn = "978-5-17-118123-4", Title = "Война и мир",
                    Description = "Роман-эпопея о русском обществе эпохи войн с Наполеоном.",
                    AuthorId = authors[0].Id, Publisher = "АСТ", PublishYear = 1869,
                    UbcBkb = "84(2)6", FinePerDay = 5.00m, CreatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Isbn = "978-5-04-094567-8", Title = "Преступление и наказание",
                    Description = "Роман о бывшем студенте Раскольникове.",
                    AuthorId = authors[1].Id, Publisher = "АСТ", PublishYear = 1866,
                    UbcBkb = "84(2)6", FinePerDay = 5.00m, CreatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Isbn = "978-5-04-116789-3", Title = "Вишнёвый сад",
                    Description = "Пьеса о распаде дворянской семьи.",
                    AuthorId = authors[2].Id, Publisher = "Эксмо", PublishYear = 1904,
                    UbcBkb = "84(2)6", FinePerDay = 3.00m, CreatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Isbn = "978-5-17-090123-1", Title = "Евгений Онегин",
                    Description = "Роман в стихах.",
                    AuthorId = authors[3].Id, Publisher = "АСТ", PublishYear = 1833,
                    UbcBkb = "84(2)6", FinePerDay = 3.00m, CreatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Isbn = "978-5-04-098765-4", Title = "Мастер и Маргарита",
                    Description = "Роман о дьяволе, посетившем Москву.",
                    AuthorId = authors[4].Id, Publisher = "Эксмо", PublishYear = 1967,
                    UbcBkb = "84(2)6", FinePerDay = 5.00m, CreatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Isbn = "978-5-4461-0953-8", Title = "Чистый код",
                    Description = "Практики написания поддерживаемого кода.",
                    AuthorId = authors[5].Id, Publisher = "Питер", PublishYear = 2008,
                    UbcBkb = "32.973", FinePerDay = 10.00m, CreatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Isbn = "978-5-4461-1342-7", Title = "Программист-прагматик",
                    Description = "Путь от подмастерья к мастеру.",
                    AuthorId = authors[6].Id, Publisher = "Питер", PublishYear = 1999,
                    UbcBkb = "32.973", FinePerDay = 10.00m, CreatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Isbn = "978-5-4461-1111-1", Title = "Искусство программирования",
                    Description = "Классика алгоритмики.",
                    AuthorId = authors[7].Id, Publisher = "Питер", PublishYear = 2010,
                    UbcBkb = "32.973", FinePerDay = 10.00m, CreatedAt = DateTime.UtcNow
                },
            };
            context.Books.AddRange(books);
            context.SaveChanges();

            // ---------- Связь книг и дисциплин ----------
            var bookDisciplines = new[]
            {
            new BookDiscipline { BookId = books[0].Id, DisciplineId = disciplines[2].Id }, // Война и мир -> Литература
            new BookDiscipline { BookId = books[1].Id, DisciplineId = disciplines[2].Id },
            new BookDiscipline { BookId = books[2].Id, DisciplineId = disciplines[2].Id },
            new BookDiscipline { BookId = books[3].Id, DisciplineId = disciplines[2].Id },
            new BookDiscipline { BookId = books[4].Id, DisciplineId = disciplines[2].Id },
            new BookDiscipline { BookId = books[5].Id, DisciplineId = disciplines[0].Id }, // Чистый код -> Программирование
            new BookDiscipline { BookId = books[5].Id, DisciplineId = disciplines[4].Id },
            new BookDiscipline { BookId = books[6].Id, DisciplineId = disciplines[0].Id }, // Прагматик -> Программирование
            new BookDiscipline { BookId = books[6].Id, DisciplineId = disciplines[3].Id },
            new BookDiscipline { BookId = books[7].Id, DisciplineId = disciplines[3].Id }, // Искусство -> Алгоритмы
        };
            context.BookDisciplines.AddRange(bookDisciplines);
            context.SaveChanges();

            // ---------- Экземпляры книг ----------
            var statuses = new[] { "Доступна", "Выдана", "На реставрации", "Списана" };
            var copies = new List<BookCopy>();
            int inventory = 1000;
            for (int i = 0; i < books.Length; i++)
            {
                int count = i < 5 ? 3 : 2; // по 3 экз. для классики, по 2 для IT
                for (int j = 0; j < count; j++)
                {
                    copies.Add(new BookCopy
                    {
                        BookId = books[i].Id,
                        InventoryNumber = ++inventory,
                        Status = statuses[(i + j) % statuses.Length],
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
            context.BookCopies.AddRange(copies);
            context.SaveChanges();

            // ---------- Группы ----------
            var groups = new[]
            {
            new Group { Name = "ИС-21", Speciality = "09.02.07 Информационные системы" },
            new Group { Name = "ИС-22", Speciality = "09.02.07 Информационные системы" },
            new Group { Name = "РК-21", Speciality = "42.02.01 Реклама" },
            new Group { Name = "ПР-23", Speciality = "09.02.07 Информационные системы" },
            new Group { Name = "ИС-31", Speciality = "09.02.07 Информационные системы" },
        };
            context.Groups.AddRange(groups);
            context.SaveChanges();

            // ---------- Читатели ----------
            var readers = new[]
            {
            new Reader { TicketNumber = "R-0001", FullName = "Иванов Иван Иванович", GroupId = groups[0].Id, Phone = "+79001112233", Email = "ivanov@example.com", RegisteredAt = DateTime.UtcNow.AddMonths(-10), IsActive = true },
            new Reader { TicketNumber = "R-0002", FullName = "Петрова Анна Сергеевна", GroupId = groups[0].Id, Phone = "+79002223344", Email = "petrova@example.com", RegisteredAt = DateTime.UtcNow.AddMonths(-9), IsActive = true },
            new Reader { TicketNumber = "R-0003", FullName = "Сидоров Пётр Алексеевич", GroupId = groups[1].Id, Phone = null, Email = "sidorov@example.com", RegisteredAt = DateTime.UtcNow.AddMonths(-8), IsActive = true },
            new Reader { TicketNumber = "R-0004", FullName = "Кузнецова Мария Олеговна", GroupId = groups[2].Id, Phone = "+79003334455", Email = "kuznetsova@example.com", RegisteredAt = DateTime.UtcNow.AddMonths(-7), IsActive = true },
            new Reader { TicketNumber = "R-0005", FullName = "Смирнов Алексей Николаевич", GroupId = groups[3].Id, Phone = "+79004445566", Email = "smirnov@example.com", RegisteredAt = DateTime.UtcNow.AddMonths(-5), IsActive = true },
            new Reader { TicketNumber = "R-0006", FullName = "Волкова Екатерина Дмитриевна", GroupId = groups[4].Id, Phone = "+79005556677", Email = "volkova@example.com", RegisteredAt = DateTime.UtcNow.AddMonths(-3), IsActive = true },
            new Reader { TicketNumber = "R-0007", FullName = "Морозов Дмитрий Викторович", GroupId = groups[1].Id, Phone = null, Email = "morozov@example.com", RegisteredAt = DateTime.UtcNow.AddMonths(-2), IsActive = false },
        };
            context.Readers.AddRange(readers);
            context.SaveChanges();

            // ---------- Пользователи ----------
            // ВНИМАНИЕ: для реального проекта используйте BCrypt/ASP.NET Identity.
            var users = new[]
            {
            new User { Login = "librarian@lib.ru", PasswordHash = "hash_lib", FirstName = "Ольга", LastName = "Библиотекарева", MiddleName = "Петровна", Role = 0, ReaderId = null },
            new User { Login = "ivanov@example.com", PasswordHash = "hash_ivanov", FirstName = "Иван", LastName = "Иванов", MiddleName = "Иванович", Role = 1, ReaderId = readers[0].Id },
            new User { Login = "petrova@example.com", PasswordHash = "hash_petrova", FirstName = "Анна", LastName = "Петрова", MiddleName = "Сергеевна", Role = 1, ReaderId = readers[1].Id },
            new User { Login = "sidorov@example.com", PasswordHash = "hash_sidorov", FirstName = "Пётр", LastName = "Сидоров", MiddleName = "Алексеевич", Role = 1, ReaderId = readers[2].Id },
            new User { Login = "teacher@example.com", PasswordHash = "hash_teacher", FirstName = "Николай", LastName = "Преподавателев", MiddleName = "Игоревич", Role = 2, ReaderId = readers[5].Id },
        };
            context.Users.AddRange(users);
            context.SaveChanges();

            // ---------- Выдачи (Loans) ----------
            var now = DateTime.UtcNow;
            // Найдём экземпляры по инвентарным номерам для наглядности
            var copyByInv = copies.ToDictionary(c => c.InventoryNumber);

            var loans = new[]
            {
            // Активная выдача — не просрочена
            new Loan
            {
                CopyId = copyByInv[1001].Id,
                ReaderId = readers[0].Id,
                LoanDate = now.AddDays(-5),
                DueDate = now.AddDays(9),
                ReturnDate = default // ещё не возвращена
            },
            // Активная выдача — скоро просрочится
            new Loan
            {
                CopyId = copyByInv[1004].Id,
                ReaderId = readers[1].Id,
                LoanDate = now.AddDays(-12),
                DueDate = now.AddDays(2),
                ReturnDate = default
            },
            // Просроченная, ещё не возвращена
            new Loan
            {
                CopyId = copyByInv[1007].Id,
                ReaderId = readers[2].Id,
                LoanDate = now.AddDays(-20),
                DueDate = now.AddDays(-6),
                ReturnDate = default
            },
            // Возвращена вовремя
            new Loan
            {
                CopyId = copyByInv[1010].Id,
                ReaderId = readers[3].Id,
                LoanDate = now.AddDays(-30),
                DueDate = now.AddDays(-16),
                ReturnDate = now.AddDays(-18)
            },
            // Возвращена с опозданием
            new Loan
            {
                CopyId = copyByInv[1013].Id,
                ReaderId = readers[4].Id,
                LoanDate = now.AddDays(-40),
                DueDate = now.AddDays(-26),
                ReturnDate = now.AddDays(-20)
            },
            // Ещё одна активная
            new Loan
            {
                CopyId = copyByInv[1016].Id,
                ReaderId = readers[5].Id,
                LoanDate = now.AddDays(-2),
                DueDate = now.AddDays(12),
                ReturnDate = default
            },
        };
            context.Loans.AddRange(loans);
            context.SaveChanges();
        }
    }
}
