using Microsoft.EntityFrameworkCore;
using FlipItBackend.Models;

namespace FlipItBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Seller> Sellers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<SellerRequest> SellerRequests { get; set; }
        public DbSet<ProductRequest> ProductRequests { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.EnrollNo)
                .IsUnique();

            modelBuilder.Entity<Seller>()
                .HasIndex(s => s.EnrollmentNumber)
                .IsUnique();
        }
    
        // Add other DbSets like Products, Books, etc. later
    }
}
