using BlogApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApplication.Context
{
    public class BlogDbContext : DbContext
    {
        public DbSet<Post> Posts { get; set; }
        public DbSet<Kullanici> Kullanici { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-J8GD9VH;Database=BlogApplication;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
