using Microsoft.EntityFrameworkCore;

namespace Domain
{
    public class HashAppContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=HashAppDb;Username=postgres;Password=123");
        }
    }
}
