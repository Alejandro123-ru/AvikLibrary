namespace AvikLibrary.Core.Models.External
{
    public class ExternalStudentDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool IsStudent { get; set; }
        public bool LivesInDormitory { get; set; }
        public int? GroupId { get; set; }
        public string? GroupName { get; set; }
    }
}
