using System.Text;
using AvikLibrary.Api.v1.dto.Ai;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Newtonsoft.Json;
using static AvikLibrary.Api.v1.dto.Ai.AiApiRequest;

namespace AvikLibrary.Core.Services.ForApi
{
    public class AiIntegration : IAiIntegration
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AiIntegration> _logger;

        private string _clientId;
        private string _authUrl;
        private string _chatUrl;
        private string _apiKey;

        private string _token;
        

        public AiIntegration(IConfiguration configuration, ILogger<AiIntegration> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _token = "";
            _clientId = _configuration["GigaChat:ClientId"] ?? "";
            _chatUrl = _configuration["GigaChat:ChatUrl"] ?? "";
            _authUrl = _configuration["GigaChat:AuthUrl"] ?? "";
            _apiKey = _configuration["GigaChat:ApiKey"] ?? "";
        }

        public async Task<AiApiResponse> AskGigaChat(string request)
        {
            if (string.IsNullOrEmpty(_token)) await GetToken();
            AiApiResponse responseMessage = null;

            using (HttpClientHandler handler = new HttpClientHandler())
            {
                // Отключаем проверку SSL-сертификатов
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;
                using (HttpClient client = new HttpClient(handler))
                {
                    var httpRequest = new HttpRequestMessage(HttpMethod.Post, _chatUrl);

                    // Добавляем заголовки запроса
                    httpRequest.Headers.Add("Accept", "application/json");
                    httpRequest.Headers.Add("Authorization", $"Bearer {_token}");

                    var dataRequest = new AiApiRequest
                    {
                        model = "GigaChat",
                        stream = false,
                        repetition_penalty = 1,
                        messages = new List<Message>
                        {
                            new()
                            {
                                role = "user",
                                content = request
                            }
                        }
                    };

                    var jsonContent = JsonConvert.SerializeObject(dataRequest);
                    httpRequest.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                    var response = await client.SendAsync(httpRequest);
                    if (!response.IsSuccessStatusCode) throw new ApiException($"Запрос к Api GigaChat не был выполнен, GigaChat вернул {response.StatusCode}", 500);
                    var responseContent = await response.Content.ReadAsStringAsync();
                    responseMessage = JsonConvert.DeserializeObject<AiApiResponse>(responseContent)!;
                }
            }
            return responseMessage;
        }

        private async Task GetToken()
        {
            ResponseToken? token = null;

            using (HttpClientHandler handler = new())
            {
                handler.ServerCertificateCustomValidationCallback = (a, b, c, d) => true;

                using (HttpClient client = new(handler))
                {
                    HttpRequestMessage request = new(HttpMethod.Post, _authUrl);

                    request.Headers.Add("Accept", "application/json");
                    request.Headers.Add("RqUID", _clientId);
                    request.Headers.Add("Authorization", $"Bearer {_apiKey}");

                    var body = new FormUrlEncodedContent(
                        new List<KeyValuePair<string, string>> 
                        {new KeyValuePair<string, string>("scope", "GIGACHAT_API_PERS")});

                    request.Content = body;

                    HttpResponseMessage response = await client.SendAsync(request);
                    if (!response.IsSuccessStatusCode) throw new ApiException($"Запрос к Api GigaChat не был выполнен, GigaChat вернул {response.StatusCode}", 500);

                    string responseBody = await response.Content.ReadAsStringAsync();
                    token = JsonConvert.DeserializeObject<ResponseToken>(responseBody)!;

                    _token = token.access_token;
                }
            }
        }

        public class ResponseToken
        {
            public string access_token { get; set; }
            public string expires_at { get; set; }
        }

    }
}
