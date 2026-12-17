namespace AvikLibrary.Core.Models.External
{
    public class ExternalSubjectDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public int ProgramsCount { get; set; }
        public int GroupsCount { get; set; }
    }
}
