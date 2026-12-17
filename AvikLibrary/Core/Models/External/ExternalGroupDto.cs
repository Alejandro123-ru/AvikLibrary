namespace AvikLibrary.Core.Models.External
{
    public class ExternalGroupDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public string? SubjectCode { get; set; }
        public int AdmissionYear { get; set; }
        public int Course { get; set; }
        public int StudentsCount { get; set; }
    }
}
