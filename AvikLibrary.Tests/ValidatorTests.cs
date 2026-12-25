using AvikLibrary.Api.v1.dto.Auth;
using AvikLibrary.Api.v1.dto.Book;
using AvikLibrary.Api.v1.dto.BookCopy;
using AvikLibrary.Api.v1.dto.Loan;
using AvikLibrary.Api.v1.dto.Reader;
using AvikLibrary.Api.v1.dto.Reservation;
using AvikLibrary.Api.v1.dto.Replenishment;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Services.ForService;
using Xunit;

namespace AvikLibrary.Tests;

public class ValidatorTests
{
    #region StringField

    [Fact]
    public void StringField_Throws_WhenNull()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.StringField("Test", null));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void StringField_Throws_WhenEmpty()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.StringField("Test", ""));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void StringField_Throws_WhenWhitespace()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.StringField("Test", "   "));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void StringField_Throws_WhenTooShort()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.StringField("Test", "ab", minLength: 5));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("минимум 5", ex.Message);
    }

    [Fact]
    public void StringField_Throws_WhenTooLong()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.StringField("Test", "this is way too long", length: 10));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("не должно превышать 10", ex.Message);
    }

    [Fact]
    public void StringField_DoesNotThrow_WhenValid()
    {
        // Should not throw
        Validator.StringField("Test", "Valid value");
        Assert.True(true);
    }

    #endregion

    #region OptionalStringField

    [Fact]
    public void OptionalStringField_DoesNotThrow_WhenNull()
    {
        Validator.OptionalStringField("Test", null);
        Assert.True(true);
    }

    [Fact]
    public void OptionalStringField_DoesNotThrow_WhenEmpty()
    {
        Validator.OptionalStringField("Test", "");
        Assert.True(true);
    }

    [Fact]
    public void OptionalStringField_Throws_WhenTooLong()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.OptionalStringField("Test", "this is too long", length: 10));
        Assert.Equal(400, ex.StatusCode);
    }

    #endregion

    #region PositiveIntField

    [Fact]
    public void PositiveIntField_Throws_WhenNull()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.PositiveIntField("Test", null));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void PositiveIntField_Throws_WhenZero()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.PositiveIntField("Test", 0));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void PositiveIntField_Throws_WhenNegative()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.PositiveIntField("Test", -1));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void PositiveIntField_DoesNotThrow_WhenPositive()
    {
        Validator.PositiveIntField("Test", 1);
        Assert.True(true);
    }

    #endregion

    #region IntField

    [Fact]
    public void IntField_Throws_WhenBelowMin()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.IntField("Test", 0, min: 1));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void IntField_Throws_WhenAboveMax()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.IntField("Test", 2001, max: 2000));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void IntField_DoesNotThrow_WhenInRange()
    {
        Validator.IntField("Test", 5, min: 1, max: 10);
        Assert.True(true);
    }

    #endregion

    #region IsbnField

    [Fact]
    public void IsbnField_Throws_WhenInvalid()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.IsbnField("ISBN", "invalid-isbn"));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("ISBN-10 или ISBN-13", ex.Message);
    }

    [Fact]
    public void IsbnField_DoesNotThrow_WhenIsbn13()
    {
        Validator.IsbnField("ISBN", "9785171181234");
        Assert.True(true);
    }

    [Fact]
    public void IsbnField_DoesNotThrow_WhenIsbn10()
    {
        Validator.IsbnField("ISBN", "517118123X");
        Assert.True(true);
    }

    #endregion

    #region YearField

    [Fact]
    public void YearField_Throws_WhenNull()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.YearField("Год", null));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void YearField_Throws_WhenTooOld()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.YearField("Год", 1400));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void YearField_Throws_WhenTooNew()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.YearField("Год", 3000));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void YearField_DoesNotThrow_WhenValid()
    {
        Validator.YearField("Год", 2024);
        Assert.True(true);
    }

    #endregion

    #region EmailField

    [Fact]
    public void EmailField_Throws_WhenInvalid()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.EmailField("Email", "invalid-email"));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void EmailField_DoesNotThrow_WhenValid()
    {
        Validator.EmailField("Email", "user@test.ru");
        Assert.True(true);
    }

    [Fact]
    public void EmailField_DoesNotThrow_WhenNullAndNotRequired()
    {
        Validator.EmailField("Email", null, required: false);
        Assert.True(true);
    }

    #endregion

    #region InList

    [Fact]
    public void InList_Throws_WhenNotInList()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.InList("Category", "invalid", new[] { "student", "teacher" }));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void InList_DoesNotThrow_WhenInList()
    {
        Validator.InList("Category", "student", new[] { "student", "teacher" });
        Assert.True(true);
    }

    #endregion

    #region Condition

    [Fact]
    public void Condition_Throws_WhenFalse()
    {
        var ex = Assert.Throws<ApiException>(() => Validator.Condition(false, "Custom error message"));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal("Custom error message", ex.Message);
    }

    [Fact]
    public void Condition_DoesNotThrow_WhenTrue()
    {
        Validator.Condition(true, "error");
        Assert.True(true);
    }

    #endregion

    #region DtoValidator Tests

    [Fact]
    public void ValidateCreateBook_Throws_WhenQuantityZero()
    {
        var dto = new CreateBook
        {
            Isbn = "9785171181234",
            Title = "Книга",
            AuthorId = 1,
            Publisher = "Изд-во",
            PublishYear = 2024,
            Quantity = 0,
            PhysicalCondition = "Good"
        };

        var ex = Assert.Throws<ApiException>(() => DtoValidator.ValidateCreateBook(dto));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void ValidateCreateBook_Throws_WhenQuantityAboveMax()
    {
        var dto = new CreateBook
        {
            Isbn = "9785171181234",
            Title = "Книга",
            AuthorId = 1,
            Publisher = "Изд-во",
            PublishYear = 2024,
            Quantity = 1001,
            PhysicalCondition = "Good"
        };

        var ex = Assert.Throws<ApiException>(() => DtoValidator.ValidateCreateBook(dto));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void ValidateCreateBook_DoesNotThrow_WhenValid()
    {
        var dto = new CreateBook
        {
            Isbn = "9785171181234",
            Title = "Книга",
            AuthorId = 1,
            Publisher = "Изд-во",
            PublishYear = 2024,
            Quantity = 5,
            PhysicalCondition = "Good"
        };

        // Should not throw
        DtoValidator.ValidateCreateBook(dto);
        Assert.True(true);
    }

    [Fact]
    public void ValidateCreateBookCopiesBatch_Throws_WhenQuantityZero()
    {
        var dto = new CreateBookCopiesBatch
        {
            BookId = 1,
            Quantity = 0,
            PhysicalCondition = "Good"
        };

        var ex = Assert.Throws<ApiException>(() => DtoValidator.ValidateCreateBookCopiesBatch(dto));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void ValidateCreateBookCopiesBatch_DoesNotThrow_WhenValid()
    {
        var dto = new CreateBookCopiesBatch
        {
            BookId = 1,
            Quantity = 3,
            PhysicalCondition = "New"
        };

        DtoValidator.ValidateCreateBookCopiesBatch(dto);
        Assert.True(true);
    }

    [Fact]
    public void ValidateCreateReservation_Throws_WhenCopyIdZero()
    {
        var dto = new CreateReservation { CopyId = 0, ReaderId = 1 };

        var ex = Assert.Throws<ApiException>(() => DtoValidator.ValidateCreateReservation(dto));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void ValidateCreateReplenishmentRequest_Throws_WhenTitleTooShort()
    {
        var dto = new CreateReplenishmentRequest { Title = "A", Message = "msg" };

        var ex = Assert.Throws<ApiException>(() => DtoValidator.ValidateCreateReplenishmentRequest(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("минимум 2", ex.Message);
    }

    [Fact]
    public void ValidateCreateReplenishmentRequest_DoesNotThrow_WhenValid()
    {
        var dto = new CreateReplenishmentRequest { Title = "Заголовок", Message = "Сообщение" };

        DtoValidator.ValidateCreateReplenishmentRequest(dto);
        Assert.True(true);
    }

    [Fact]
    public void ValidateLogin_Throws_WhenLoginTooShort()
    {
        var dto = new LoginRequest { Login = "ab", Password = "password123" };

        var ex = Assert.Throws<ApiException>(() => DtoValidator.ValidateLogin(dto));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("минимум 3", ex.Message);
    }

    [Fact]
    public void ValidateLogin_DoesNotThrow_WhenValid()
    {
        var dto = new LoginRequest { Login = "user@test.ru", Password = "password123" };

        DtoValidator.ValidateLogin(dto);
        Assert.True(true);
    }

    #endregion
}
