namespace AvikLibrary.Api.v1.dto.Loan
{
    public class CreateLoan
    {
        public int CopyId { get; set; }
        public int ReaderId { get; set; }
        public DateTime DueDate { get; set; }
    }
}
