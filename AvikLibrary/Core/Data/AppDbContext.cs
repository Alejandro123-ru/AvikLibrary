using AvikLibrary.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AvikLibrary.Core.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Discipline> Disciplines { get; set; }
        public DbSet<BookDiscipline> BookDisciplines { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Составной ключ для BookDiscipline
            modelBuilder.Entity<BookDiscipline>()
                .HasKey(bd => new { bd.BookId, bd.DisciplineId });

            modelBuilder.Entity<BookCopy>()
                .Property(c => c.Status)
                .HasConversion(
                    v => v.ToString(),
                    v => (BookCopyStatus)Enum.Parse(typeof(BookCopyStatus), v));

            modelBuilder.Entity<Book>().HasIndex(b => b.Isbn).IsUnique();
            modelBuilder.Entity<Reader>().HasIndex(r => r.TicketNumber).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Login).IsUnique();
            modelBuilder.Entity<BookCopy>().HasIndex(c => c.InventoryNumber).IsUnique();
        }
    }
}
