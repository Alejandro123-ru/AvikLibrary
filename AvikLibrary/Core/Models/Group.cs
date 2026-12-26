namespace AvikLibrary.Core.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Speciality { get; set; } = null!;

        public virtual ICollection<Reader> Readers { get; set; } = null!;
    }
}
