
using Microsoft.EntityFrameworkCore;

namespace myApiProject.Models
{
    public class MyApiContext:DbContext
    {
        public MyApiContext(DbContextOptions<MyApiContext> options):base(options)
        {
            
        }
        public DbSet<User> Users { get; set; }

    }
}
