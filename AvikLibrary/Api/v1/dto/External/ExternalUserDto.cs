namespace AvikLibrary.Api.v1.dto.External
{
    /// <summary>
    /// Данные пользователя из внешней системы (студент, преподаватель, библиотекарь).
    /// Получайте через HttpClient из внешнего API. Контракт уточняется позже.
    /// </summary>
    public class ExternalUserDto
    {
        public int ExternalId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // student / teacher / librarian
        public int? ExternalGroupId { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}
