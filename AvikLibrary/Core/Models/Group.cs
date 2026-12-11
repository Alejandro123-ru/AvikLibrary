namespace AvikLibrary.Core.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Speciality { get; set; }

        public virtual ICollection<Reader> Readers { get; set; } = null!;
    }
}
