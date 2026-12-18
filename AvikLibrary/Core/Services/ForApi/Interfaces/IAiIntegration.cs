using AvikLibrary.Api.v1.dto.Ai;

namespace AvikLibrary.Core.Services.ForApi.Interfaces
{
    public interface IAiIntegration
    {
        Task<AiApiResponse> AskGigaChat(string request);
    }
}
