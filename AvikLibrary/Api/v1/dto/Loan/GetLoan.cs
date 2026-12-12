namespace AvikLibrary.Api.v1.dto.Loan
{
    using AvikLibrary.Api.v1.dto.Book;
    using AvikLibrary.Api.v1.dto.BookCopy;
    using AvikLibrary.Api.v1.dto.Reader;

    public class GetLoanResponse
    {
        public int Id { get; set; }
        public int CopyId { get; set; }
        public int ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int? LibrarianId { get; set; }
        public bool IsOverdue => ReturnDate == null && DueDate < DateTime.UtcNow.Date;
        public decimal? FineAmount { get; set; }
        public GetBookCopyResponse? Copy { get; set; }
        public GetReaderResponse? Reader { get; set; }
    }

    public class GetLoansResponse
    {
        public List<GetLoanResponse> Loans { get; set; } = new();
    }

    public class GetLoansRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? ReaderId { get; set; }
        public bool? OverdueOnly { get; set; }
    }
}
