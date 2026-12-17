using AvikLibrary.Core.Models.External;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface IExternalLibraryClient
    {
        Task<string> GetAdminTokenAsync(CancellationToken ct = default);
        Task<IEnumerable<ExternalSubjectDto>> GetSubjectsAsync(CancellationToken ct = default);
        Task<IEnumerable<ExternalGroupDto>> GetGroupsAsync(int? subjectId = null, CancellationToken ct = default);
        Task<IEnumerable<ExternalStudentDto>> GetGroupStudentsAsync(int groupId, CancellationToken ct = default);
        Task<IEnumerable<ExternalUserDto>> GetAdminUsersAsync(CancellationToken ct = default);
    }
}
