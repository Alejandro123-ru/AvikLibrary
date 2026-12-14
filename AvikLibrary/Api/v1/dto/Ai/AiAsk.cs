namespace AvikLibrary.Api.v1.dto.Ai
{
    public class AiAskRequest
    {
        public int BookId { get; set; }
        public string Question { get; set; } = string.Empty;
    }

    public class AiAskResponse
    {
        public string Answer { get; set; } = string.Empty;
    }
}
