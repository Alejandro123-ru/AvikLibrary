namespace AvikLibrary.Core.Models.External
{
    public class ExternalUserDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = null!; // "Applicant" | "Officer" | "Admin"
        public bool IsActive { get; set; }
        public string FullName { get; set; } = null!;
    }
}
