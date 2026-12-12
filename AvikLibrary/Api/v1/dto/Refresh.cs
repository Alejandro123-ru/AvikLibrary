namespace AvikLibrary.Api.v1.dto
{
    public class RefreshRequest
    {
        public string RefreshToken { get; set; } = null!;
    }

    public class RefreshResponse
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
    }
}
