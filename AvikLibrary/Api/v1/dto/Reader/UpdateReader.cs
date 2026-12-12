namespace AvikLibrary.Api.v1.dto.Reader
{
    public class UpdateReader
    {
        public string FullName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int? GroupId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
    }
}
