using AvikLibrary.Api.v1.dto.Auth;
using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Api.v1.dto.BookCopy;
using AvikLibrary.Api.v1.dto.Loan;
using AvikLibrary.Api.v1.dto.Reader;
using AvikLibrary.Api.v1.dto.Reservation;
using AvikLibrary.Api.v1.dto.Replenishment;
using AvikLibrary.Core.Middleware;

namespace AvikLibrary.Core.Services.ForService
{
    public static class DtoValidator
    {
        // ---------- Книги ----------

        public static void ValidateCreateBook(CreateBook dto)
        {
            Validator.IsbnField(nameof(dto.Isbn), dto.Isbn, required: true);
            Validator.StringField(nameof(dto.Title), dto.Title, minLength: 2, length: 255);
            Validator.OptionalStringField(nameof(dto.Description), dto.Description, length: 1000);
            Validator.StringField(nameof(dto.Publisher), dto.Publisher, length: 255);
            Validator.YearField(nameof(dto.PublishYear), dto.PublishYear);
            Validator.OptionalStringField(nameof(dto.UbcBkb), dto.UbcBkb, length: 50);
            Validator.IntField(nameof(dto.Quantity), dto.Quantity, min: 1, max: 1000);
            Validator.StringField(nameof(dto.PhysicalCondition), dto.PhysicalCondition, length: 50);
        }

        public static void ValidateUpdateBook(UpdateBook dto)
        {
            Validator.IsbnField(nameof(dto.Isbn), dto.Isbn, required: true);
            Validator.StringField(nameof(dto.Title), dto.Title, minLength: 2, length: 255);
            Validator.OptionalStringField(nameof(dto.Description), dto.Description, length: 1000);
            Validator.StringField(nameof(dto.Publisher), dto.Publisher, length: 255);
            Validator.YearField(nameof(dto.PublishYear), dto.PublishYear);
            Validator.OptionalStringField(nameof(dto.UbcBkb), dto.UbcBkb, length: 50);
        }

        // ---------- Экземпляры ----------

        public static void ValidateCreateBookCopy(CreateBookCopy dto)
        {
            Validator.PositiveIntField(nameof(dto.BookId), dto.BookId);
            Validator.PositiveIntField(nameof(dto.InventoryNumber), dto.InventoryNumber);
        }

        public static void ValidateUpdateBookCopyStatus(UpdateBookCopyStatus dto)
        {
            // Статус задаётся через enum, дополнительная проверка не требуется
        }

        public static void ValidateCreateBookCopiesBatch(CreateBookCopiesBatch dto)
        {
            Validator.PositiveIntField(nameof(dto.BookId), dto.BookId);
            Validator.IntField(nameof(dto.Quantity), dto.Quantity, min: 1, max: 1000);
            Validator.StringField(nameof(dto.PhysicalCondition), dto.PhysicalCondition, length: 50);
        }

        // ---------- Выдачи ----------

        public static void ValidateCreateLoan(CreateLoan dto)
        {
            Validator.PositiveIntField(nameof(dto.CopyId), dto.CopyId);
            Validator.PositiveIntField(nameof(dto.ReaderId), dto.ReaderId);
            Validator.DateField(nameof(dto.DueDate), dto.DueDate, required: true, min: DateTime.UtcNow.Date);
        }

        public static void ValidateReturnLoan(ReturnLoan dto)
        {
            Validator.PositiveIntField(nameof(dto.LoanId), dto.LoanId);
            if (dto.ReturnDate.HasValue)
                Validator.DateField(nameof(dto.ReturnDate), dto.ReturnDate.Value, max: DateTime.UtcNow.Date);
        }

        // ---------- Читатели ----------

        public static void ValidateCreateReader(CreateReader dto)
        {
            Validator.StringField(nameof(dto.TicketNumber), dto.TicketNumber, minLength: 2, length: 50);
            Validator.StringField(nameof(dto.FullName), dto.FullName, minLength: 2, length: 255);
            Validator.StringField(nameof(dto.Category), dto.Category, length: 20);
            Validator.InList(nameof(dto.Category), dto.Category, new[] { "student", "teacher" });
            if (dto.GroupId.HasValue)
                Validator.IntField(nameof(dto.GroupId), dto.GroupId.Value, min: 1, max: int.MaxValue);
            Validator.OptionalStringField(nameof(dto.Phone), dto.Phone, length: 20);
            Validator.EmailField(nameof(dto.Email), dto.Email, required: false);
        }

        public static void ValidateUpdateReader(UpdateReader dto)
        {
            Validator.StringField(nameof(dto.FullName), dto.FullName, minLength: 2, length: 255);
            Validator.StringField(nameof(dto.Category), dto.Category, length: 20);
            Validator.InList(nameof(dto.Category), dto.Category, new[] { "student", "teacher" });
            if (dto.GroupId.HasValue)
                Validator.IntField(nameof(dto.GroupId), dto.GroupId.Value, min: 1, max: int.MaxValue);
            Validator.OptionalStringField(nameof(dto.Phone), dto.Phone, length: 20);
            Validator.EmailField(nameof(dto.Email), dto.Email, required: false);
        }

        // ---------- Бронирования ----------

        public static void ValidateCreateReservation(CreateReservation dto)
        {
            Validator.PositiveIntField(nameof(dto.CopyId), dto.CopyId);
            Validator.PositiveIntField(nameof(dto.ReaderId), dto.ReaderId);
        }

        // ---------- Заявки на пополнение ----------

        public static void ValidateCreateReplenishmentRequest(CreateReplenishmentRequest dto)
        {
            Validator.StringField(nameof(dto.Title), dto.Title, minLength: 2, length: 255);
            Validator.OptionalStringField(nameof(dto.Message), dto.Message, length: 1000);
        }

        // ---------- Авторизация ----------

        public static void ValidateLogin(LoginRequest dto)
        {
            Validator.StringField(nameof(dto.Login), dto.Login, minLength: 3, length: 100);
            Validator.StringField(nameof(dto.Password), dto.Password, minLength: 6, length: 100);
        }
    }
}
