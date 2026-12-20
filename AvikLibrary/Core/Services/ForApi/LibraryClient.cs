using System.Net;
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
        private string? _adminToken;
        private DateTime? _tokenExpiry;

        public LibraryClient(HttpClient httpClient, IConfiguration configuration, ILogger<LibraryClient> logger)
        {
            _httpClient = httpClient;
            _config = configuration;
            _logger = logger;

            _adminToken = _config["ExternalApi:MasterToken"];
            var baseUrl = _config["ExternalApi:BaseUrl"];
            if (!string.IsNullOrWhiteSpace(baseUrl))
            {
                _httpClient.BaseAddress = new Uri(baseUrl.TrimEnd('/'));
            }
            else
            {
                _logger.LogWarning("ExternalApi:BaseUrl не задан в конфигурации. Внешняя синхронизация не будет работать.");
            }
        }

        private async Task EnsureTokenAsync(CancellationToken ct)
        {
            if (!string.IsNullOrEmpty(_adminToken) && _tokenExpiry.HasValue && _tokenExpiry.Value > DateTime.UtcNow.AddMinutes(5))
                return;

            var login = _config["ExternalApi:AdminLogin"];
            var password = _config["ExternalApi:AdminPassword"];

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("ExternalApi:AdminLogin или ExternalApi:AdminPassword не заданы в конфигурации.");

            var loginRequest = new { email = login, password = password };
            var json = JsonSerializer.Serialize(loginRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _logger.LogInformation("Получение admin-токена из внешнего API...");
            var response = await _httpClient.PostAsync("/api/Auth/admin-token", content, ct);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("Ошибка получения admin-токена: {StatusCode} {Body}", response.StatusCode, errorBody);
                throw new HttpRequestException($"Не удалось получить admin-токен: {response.StatusCode}");
            }

            var responseJson = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(responseJson);
            var root = doc.RootElement;

            _adminToken = root.GetProperty("token").GetString() ?? throw new InvalidOperationException("Токен не возвращён внешним API.");

            if (root.TryGetProperty("expiresAt", out var expiresEl) && expiresEl.ValueKind != JsonValueKind.Null)
            {
                _tokenExpiry = DateTime.Parse(expiresEl.GetString()!);
            }
            else
            {
                _tokenExpiry = DateTime.UtcNow.AddHours(24);
            }

            _logger.LogInformation("Admin-токен получен, истекает: {Expiry}", _tokenExpiry);
        }

        private async Task<HttpResponseMessage> SendAuthenticatedAsync(HttpMethod method, string url, object? body = null, CancellationToken ct = default)
        {
            await EnsureTokenAsync(ct);

            var request = new HttpRequestMessage(method, url);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _adminToken);

            if (body != null)
            {
                var json = JsonSerializer.Serialize(body);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            return await _httpClient.SendAsync(request, ct);
        }

        public async Task<string> GetAdminTokenAsync(CancellationToken ct = default)
        {
            await EnsureTokenAsync(ct);
            return _adminToken!;
        }

        public async Task<IEnumerable<ExternalSubjectDto>> GetSubjectsAsync(CancellationToken ct = default)
        {
            var response = await SendAuthenticatedAsync(HttpMethod.Get, "/api/Subjects", ct: ct);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(ct);
            return JsonSerializer.Deserialize<List<ExternalSubjectDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ExternalSubjectDto>();
        }

        public async Task<IEnumerable<ExternalGroupDto>> GetGroupsAsync(int? subjectId = null, CancellationToken ct = default)
        {
            var url = subjectId.HasValue ? $"/api/Groups?subjectId={subjectId.Value}" : "/api/Groups";
            var response = await SendAuthenticatedAsync(HttpMethod.Get, url, ct: ct);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(ct);
            return JsonSerializer.Deserialize<List<ExternalGroupDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ExternalGroupDto>();
        }

        public async Task<IEnumerable<ExternalStudentDto>> GetGroupStudentsAsync(int groupId, CancellationToken ct = default)
        {
            var response = await SendAuthenticatedAsync(HttpMethod.Get, $"/api/Groups/{groupId}/students", ct: ct);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(ct);
            return JsonSerializer.Deserialize<List<ExternalStudentDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ExternalStudentDto>();
        }

        public async Task<IEnumerable<ExternalUserDto>> GetAdminUsersAsync(CancellationToken ct = default)
        {
            var response = await SendAuthenticatedAsync(HttpMethod.Get, "/api/Users", ct: ct);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(ct);
            return JsonSerializer.Deserialize<List<ExternalUserDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ExternalUserDto>();
        }
    }
}
