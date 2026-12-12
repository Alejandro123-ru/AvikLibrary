namespace AvikLibrary.Api.v1.dto.External
{
    /// <summary>
    /// Информация о читателе, полученная из внешнего API.
    /// Используется для локального создания/обновления читателя в библиотеке.
    /// </summary>
    public class ExternalReaderInfo
    {
        public int ExternalId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int? ExternalGroupId { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}
