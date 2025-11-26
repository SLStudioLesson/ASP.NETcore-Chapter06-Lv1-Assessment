using Microsoft.EntityFrameworkCore;

namespace Chapter2Assessment.Models;

public class AppDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "C#の絵本", IsRead = false },
            new Book { Id = 2, Title = "1週間でC#の基礎が学べる本", IsRead = false },
            new Book { Id = 3, Title = "Effective C#", IsRead = false },
            new Book { Id = 4, Title = "コーディングを支える技術", IsRead = false },
            new Book { Id = 5, Title = "リーダブルコード", IsRead = false }
        );
    }

}

