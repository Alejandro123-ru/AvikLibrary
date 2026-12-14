namespace AvikLibrary.Api.v1.dto.Auth
{
    public class LogoutRequest
    {
        public string RefreshToken { get; set; } = default!;
    }
}
