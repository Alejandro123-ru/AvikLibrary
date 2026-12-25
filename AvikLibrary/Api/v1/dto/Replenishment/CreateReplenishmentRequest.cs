namespace AvikLibrary.Api.v1.dto.Replenishment
{
    public class CreateReplenishmentRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Message { get; set; }
    }

    public class GetReplenishmentRequestResponse
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsReviewed { get; set; }
    }
}
