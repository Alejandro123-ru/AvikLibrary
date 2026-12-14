using System.Text;
using AvikLibrary.Api.v1.dto.Ai;
using AvikLibrary.Core.Data;
using AvikLibrary.Core.Middleware;
using AvikLibrary.Core.Services.ForApi.Interfaces;
using Newtonsoft.Json;
using static AvikLibrary.Api.v1.dto.Ai.AiApiRequest;

namespace AvikLibrary.Core.Services.ForApi
{
    public class AiIntegration : IAiIntegration
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        private string _clientId;
        private string _url;
        private string _key;

        private string _token;
        

        public AiIntegration(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _token = "";
            _clientId = _configuration["GigaChat:ClientId"] ?? "";
            _url = _configuration["GigaChat:Url"] ?? "";
            _key = _configuration["GigaChat:ApiKey"] ?? "";
        }

        public async Task<AiApiResponse> AskGigaChat(string request)
        {
            if (string.IsNullOrEmpty(_token)) await GetToken();
            AiApiResponse responseMessage = null;

            using (HttpClientHandler Handler = new HttpClientHandler())
            {
                // Отключаем проверку SSL-сертификатов
                Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;
                using (HttpClient Client = new HttpClient(Handler))
                {
                    HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Post, _url);

                    // Добавляем заголовки запроса
                    httpRequest.Headers.Add("Accept", "application/json"); 
                    httpRequest.Headers.Add("Authorization", $"Bearer {_key}");

                    AiApiRequest DataRequest = new()
                    {
                        model = "GigaChat",
                        stream = false, 
                        repetition_penalty = 1, 
                        messages = new List<Message>() 
                        {
                            new() 
                            {
                                role = "user", 
                                content = request 
                            }
                        }
                    };

                    string JsonContent = JsonConvert.SerializeObject(DataRequest);
                    httpRequest.Content = new StringContent(JsonContent, Encoding.UTF8, "application/json");
                    HttpResponseMessage Response = await Client.SendAsync(httpRequest);
                    if (!Response.IsSuccessStatusCode) throw new ApiException("Запрос к Api GigaChat не был выполнен", 500);
                    string ResponseContent = await Response.Content.ReadAsStringAsync();
                    responseMessage = JsonConvert.DeserializeObject<AiApiResponse>(ResponseContent)!;
                }
            }
            return responseMessage;
        }

        private async Task GetToken()
        {
            ResponseToken token = null;

            using (HttpClientHandler handler = new())
            {
                handler.ServerCertificateCustomValidationCallback = (a, b, c, d) => true;

                using (HttpClient client = new(handler))
                {
                    HttpRequestMessage request = new(HttpMethod.Post, _url);

                    request.Headers.Add("Accept", "application/json");
                    request.Headers.Add("RqUID", _clientId);
                    request.Headers.Add("Authorization", $"Bearer {_key}");

                    var body = new FormUrlEncodedContent(
                        new List<KeyValuePair<string, string>> 
                        {new KeyValuePair<string, string>("scope", "GIGACHAT_API_PERS")});

                    request.Content = body;

                    HttpResponseMessage response = await client.SendAsync(request);
                    if (!response.IsSuccessStatusCode) throw new ApiException("Запрос к Api GigaChat не был выполнен", 500);

                    string responseBody = await response.Content.ReadAsStringAsync();
                    token = JsonConvert.DeserializeObject<ResponseToken>(responseBody)!;

                    _token = token.access_token;
                }
            }
        }

        public class ResponseToken
        {
            /// <summary>
            /// Токен
            /// </summary>
            public string access_token { get; set; }
            /// <summary>
            /// Срок когда токен истекает
            /// </summary>
            public string expires_at { get; set; }
        }

    }
}
