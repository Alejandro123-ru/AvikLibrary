namespace AvikLibrary.Api.v1.dto.External
{
    /// <summary>
    /// Данные учебной группы из внешней системы.
    /// Получайте через HttpClient из внешнего API. Контракт уточняется позже.
    /// </summary>
    public class ExternalGroupDto
    {
        public int ExternalId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public int Course { get; set; }
    }
}
