using AvikLibrary.Api.v1.dto.Book;

namespace AvikLibrary.Api.v1.dto.Loan
{
    public class GetLoanResponse
    {
        public string BookName { get; set; } = null!;
        public string BookAuthor { get; set; } = null!;
        public string BookDescription { get; set; } = null!;
        public string ReaderFullName { get; set; } = null!;
        public string ReaderGroup { get; set; } = null!;
        public string ReaderTicketNumber { get; set; } = null!;
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime ReturnDate { get; set; }
    }

    public class GetLoansResponse
    {
        public List<GetLoanResponse> Loans { get; set; } = new List<GetLoanResponse>();
    }
}
