namespace AvikLibrary.Api.v1.dto.Loan
{
    public class PostLoanRequest
    {
        public int CopyId { get; set; }
        public int ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
    }

    public class PostLoanResponse
    {
        public string BookName { get; set; } = null!;
        public string BookAuthor { get; set; } = null!;
        public string BookDescription { get; set; } = null!;
        public string ReaderFullName { get; set; } = null!;
        public string ReaderGroup { get; set; } = null!;
        public string ReaderTicketNumber { get; set; } = null!;
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
    }
}
