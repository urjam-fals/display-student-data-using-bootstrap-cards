using Faller_ELNET1_MVC.Models;
using Microsoft.EntityFrameworkCore;
namespace Faller_ELNET1_MVC.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Student>()
            //    //.HasIndex(s => s.Email)
            //    //.IsUnique();  // Ensures Email must be unique

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Student> Students { get; set; }
    }
}
