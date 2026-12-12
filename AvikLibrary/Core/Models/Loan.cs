namespace AvikLibrary.Core.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public int CopyId { get; set; }
        public int ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int? LibrarianId { get; set; }

        public BookCopy Copy { get; set; }
        public Reader Reader { get; set; }
    }
}
