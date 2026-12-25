namespace AvikLibrary.Api.v1.dto.BookCopy
{
    public class CreateBookCopiesBatch
    {
        public int BookId { get; set; }
        public int Quantity { get; set; } = 1;
        public string PhysicalCondition { get; set; } = "Good";
    }
}
