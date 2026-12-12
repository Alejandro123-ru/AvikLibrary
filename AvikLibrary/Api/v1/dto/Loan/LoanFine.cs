namespace AvikLibrary.Api.v1.dto.Loan
{
    public class LoanFine
    {
        public int LoanId { get; set; }
        public int ReaderId { get; set; }
        public int CopyId { get; set; }
        public decimal FinePerDay { get; set; }
        public int OverdueDays { get; set; }
        public decimal TotalFine { get; set; }
        public bool IsPaid { get; set; }
    }
}
