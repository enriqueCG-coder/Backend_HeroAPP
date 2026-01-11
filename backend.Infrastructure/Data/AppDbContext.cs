using backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;


namespace backend.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Hero> Heroes => Set<Hero>();
        public DbSet<Power> Powers => Set<Power>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Power>()
                .HasIndex(p => new { p.HeroId, p.Name })
                .IsUnique();

            modelBuilder.Entity<Hero>().HasData(
                new Hero { Id = 1, Name = "Batman", Alias = "The Dark Knight" },
                new Hero { Id = 2, Name = "Spider-Man", Alias = "Friendly Neighbor" },
                new Hero { Id = 3, Name = "Flash", Alias = "The Fastest Man" },
                new Hero { Id = 4, Name = "Green Lantern" },
                new Hero { Id = 5, Name = "Thor", Alias = "God of Thunder" },
                new Hero { Id = 6, Name = "Captain America", Alias = "The First Avenger" }
            );
        }
    }

}
