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

        public virtual BookCopy Copy { get; set; } = null!;
        public virtual Reader Reader { get; set; } = null!;
    }
}
