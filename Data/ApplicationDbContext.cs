using Microsoft.EntityFrameworkCore;
using StudentApp.Models;

namespace StudentApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().HasIndex(s => s.Email).IsUnique();

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FirstName = "Аружан", LastName = "Нұрланқызы", Specialty = "Бағдарламалық инженерия", Email = "aruzhan@example.kz" },
            new Student { Id = 2, FirstName = "Данияр", LastName = "Серікұлы", Specialty = "Ақпараттық жүйелер", Email = "daniyar@example.kz" },
            new Student { Id = 3, FirstName = "Айжан", LastName = "Қасымова", Specialty = "Деректер ғылымы", Email = "aizhan@example.kz" },
            new Student { Id = 4, FirstName = "Нұрсұлтан", LastName = "Әлімов", Specialty = "Киберқауіпсіздік", Email = "nursultan@example.kz" },
            new Student { Id = 5, FirstName = "Әсем", LastName = "Төлеубаева", Specialty = "Бағдарламалық инженерия", Email = "asem@example.kz" },
            new Student { Id = 6, FirstName = "Әлібек", LastName = "Жұмабай", Specialty = "Жасанды интеллект", Email = "alibek@example.kz" },
            new Student { Id = 7, FirstName = "Меруерт", LastName = "Болатқызы", Specialty = "Ақпараттық жүйелер", Email = "meruert@example.kz" },
            new Student { Id = 8, FirstName = "Санжар", LastName = "Ибраев", Specialty = "Киберқауіпсіздік", Email = "sanzhar@example.kz" });
    }
}
