using AvikLibrary.Core.Models.External;

namespace AvikLibrary.Core.Services.ForApi
{
    public class ExternalDataContext
    {
        public List<ExternalSubjectDto> Subjects { get; set; } = new();
        public List<ExternalGroupDto> Groups { get; set; } = new();
        public List<ExternalStudentDto> Students { get; set; } = new();
        public List<ExternalUserDto> Users { get; set; } = new();
        public DateTime LastSyncedAt { get; set; }
        public bool IsSynced { get; set; }
        public string? LastError { get; set; }
    }
}
