using logDemoApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace logDemoApplication.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products"); 
                entity.HasKey(p => p.id);   

                entity.Property(p => p.price)
                      .HasColumnType("decimal(18,2)"); 
            });
        }
    }
}
