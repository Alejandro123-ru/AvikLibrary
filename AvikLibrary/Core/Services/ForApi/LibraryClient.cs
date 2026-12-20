using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AvikLibrary.Core.Models.External;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AvikLibrary.Core.Services.ForApi
{
    public class LibraryClient : ILibraryClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ILogger<LibraryClient> _logger;
        private readonly string _masterToken;

        public LibraryClient(HttpClient httpClient, IConfiguration configuration, ILogger<LibraryClient> logger)
        {
            _httpClient = httpClient;
            _config = configuration;
            _logger = logger;

            _masterToken = _config["ExternalApi:MasterToken"]
                ?? throw new InvalidOperationException("ExternalApi:MasterToken не задан в конфигурации.");

            var baseUrl = _config["ExternalApi:BaseUrl"];
            if (!string.IsNullOrWhiteSpace(baseUrl))
            {
                _httpClient.BaseAddress = new Uri(baseUrl.TrimEnd('/'));
            }
            else
            {
                _logger.LogWarning("ExternalApi:BaseUrl не задан в конфигурации. Внешняя синхронизация не будет работать.");
            }

            _logger.LogInformation("LibraryClient инициализирован с MasterToken.");
        }

        private async Task<HttpResponseMessage> SendAuthenticatedAsync(HttpMethod method, string url, object? body = null, CancellationToken ct = default)
        {
            var request = new HttpRequestMessage(method, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _masterToken);

            if (body != null)
            {
                var json = JsonSerializer.Serialize(body);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            return await _httpClient.SendAsync(request, ct);
        }

        private static async Task<List<T>> DeserializeListAsync<T>(HttpResponseMessage response, CancellationToken ct)
        {
            var json = await response.Content.ReadAsStringAsync(ct);
            return JsonSerializer.Deserialize<List<T>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<T>();
        }

        public async Task<IEnumerable<ExternalSubjectDto>> GetSubjectsAsync(CancellationToken ct = default)
        {
            var response = await SendAuthenticatedAsync(HttpMethod.Get, "/api/Subjects", ct: ct);
            response.EnsureSuccessStatusCode();
            return await DeserializeListAsync<ExternalSubjectDto>(response, ct);
        }

        public async Task<IEnumerable<ExternalGroupDto>> GetGroupsAsync(int? subjectId = null, CancellationToken ct = default)
        {
            var url = subjectId.HasValue ? $"/api/Groups?subjectId={subjectId.Value}" : "/api/Groups";
            var response = await SendAuthenticatedAsync(HttpMethod.Get, url, ct: ct);
            response.EnsureSuccessStatusCode();
            return await DeserializeListAsync<ExternalGroupDto>(response, ct);
        }

        public async Task<IEnumerable<ExternalStudentDto>> GetGroupStudentsAsync(int groupId, CancellationToken ct = default)
        {
            var response = await SendAuthenticatedAsync(HttpMethod.Get, $"/api/Groups/{groupId}/students", ct: ct);
            response.EnsureSuccessStatusCode();
            return await DeserializeListAsync<ExternalStudentDto>(response, ct);
        }

        public async Task<IEnumerable<ExternalUserDto>> GetAdminUsersAsync(CancellationToken ct = default)
        {
            var response = await SendAuthenticatedAsync(HttpMethod.Get, "/api/Users", ct: ct);
            response.EnsureSuccessStatusCode();
            return await DeserializeListAsync<ExternalUserDto>(response, ct);
        }
    }
}
