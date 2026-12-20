using ListeCourses.DataAccess.Configuration;
using ListeCourses.Models;
using Microsoft.EntityFrameworkCore;

namespace ListeCourses.DataAccess.Contexts
{
    public class ListeCourseDbContext : DbContext
    {
        public ListeCourseDbContext(DbContextOptions<ListeCourseDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ListeCourseConfiguration());
        }
        public DbSet<ListeCourse> ListeCourses { get; set; }
    }
}
