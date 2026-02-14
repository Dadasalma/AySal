using AySal.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AySal.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuration des propriétés
            builder.Entity<Movie>()
                .Property(m => m.BoxOffice)
                .HasPrecision(18, 2);

            // REMOVED: HasData - We use SeedData.cs instead
            // HasData causes issues with migrations and data duplication
        }
    }
}