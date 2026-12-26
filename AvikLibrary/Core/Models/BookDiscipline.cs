namespace AvikLibrary.Core.Models
{
    public class BookDiscipline
    {
        public int BookId { get; set; }
        public int DisciplineId { get; set; }

        public Book Book { get; set; } = null!;
        public Discipline Discipline { get; set; } = null!;
    }
}
