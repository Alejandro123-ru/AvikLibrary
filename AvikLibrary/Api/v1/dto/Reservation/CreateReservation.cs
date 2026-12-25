namespace AvikLibrary.Api.v1.dto.Reservation
{
    public class CreateReservation
    {
        public int CopyId { get; set; }
        public int ReaderId { get; set; }
    }

    public class GetReservationResponse
    {
        public int Id { get; set; }
        public int CopyId { get; set; }
        public int ReaderId { get; set; }
        public DateTime ReservedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsPickedUp { get; set; }
        public bool IsCancelled { get; set; }
    }
}
