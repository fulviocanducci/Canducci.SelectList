using Microsoft.EntityFrameworkCore;

namespace WebAppSelectList.Models
{
    public class DatabaseCtx : DbContext
    {
        public DbSet<Source> Sources { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Source>(c =>
            {
                c.ToTable("sources");
                c.HasKey(x => x.Id);
                c.Property(c => c.Id).HasColumnName("id").ValueGeneratedOnAdd();
                c.Property(c => c.Text).HasColumnName("text");
                c.Property(c => c.Selected).HasColumnName("selected");
                c.Property(c => c.Disabled).HasColumnName("disabled");
            });
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlite("Data Source=database.db")
                .LogTo(Console.WriteLine, LogLevel.Information);
        }

    }
}
