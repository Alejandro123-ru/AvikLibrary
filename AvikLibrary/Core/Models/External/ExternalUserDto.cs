namespace AvikLibrary.Core.Models.External
{
    public class ExternalUserDto
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; } // "Applicant" | "Officer" | "Admin"
        public bool IsActive { get; set; }
        public string? FullName { get; set; }
        public string? Position { get; set; }
        public string? Department { get; set; }
        public bool? IsStudent { get; set; }
        public int ApplicationsCount { get; set; }
    }
}
