using FirstWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstWebApi.Data
{
    public class FirstApiContext : DbContext
    {
        public FirstApiContext(DbContextOptions<FirstApiContext> options) : base(options)
        {
        }
        // Define DbSet properties for your entities here
        // For example:
        // public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure your entity relationships and constraints here
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new() { ID = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
                new Book { ID = 2, Title = "To Kill a,", Author = "Harper Lee", YearPublished = 1960 },
                new Book { ID = 3, Title = "1984", Author = "George Orwell", YearPublished = 1949 }

            );
        }

        public DbSet<Book> Books { get; set; }
    }
}
