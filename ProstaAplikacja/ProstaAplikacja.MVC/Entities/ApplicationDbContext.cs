using Microsoft.EntityFrameworkCore;

namespace ProstaAplikacja.MVC.Entities
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<GryEntity> Gry {  get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ProstaAplikacjaMVC;Trusted_Connection=True;");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
