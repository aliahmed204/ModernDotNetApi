using ApiProject2.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiProject2.Data
{
    public class AppBbContext : DbContext
    {
        public AppBbContext(DbContextOptions<AppBbContext> options) : base(options)
        {
            
        }

        public DbSet<User> users { get; set; }

        public DbSet<Course> courses { get; set; }

        public DbSet<CourseRegisteration> courseRegisterations { get; set; }
    }
}
