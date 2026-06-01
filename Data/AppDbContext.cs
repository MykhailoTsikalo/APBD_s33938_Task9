using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Task9.Models;

namespace Task9.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<UserNote> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var adminId = 1;
            modelBuilder.Entity<AppUser>().HasData(new AppUser
            {
                Id = adminId,
                Email = "admin@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("AdminPass123!"),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            });
        }
    }
}