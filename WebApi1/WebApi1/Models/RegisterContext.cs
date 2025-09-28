using Microsoft.EntityFrameworkCore;

namespace Webapi1.Models
{
    public class RegisterContext : DbContext
    {
        public RegisterContext(DbContextOptions<RegisterContext> options) : base(options)
        {
        }

        // Example table (DbSet)
        public DbSet<Register> Registers { get; set; }
    }
}
