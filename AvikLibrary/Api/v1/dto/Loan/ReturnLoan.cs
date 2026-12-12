namespace AvikLibrary.Api.v1.dto.Loan
{
    public class ReturnLoan
    {
        public int LoanId { get; set; }
        public DateTime? ReturnDate { get; set; } // если null — текущая дата
    }
}
