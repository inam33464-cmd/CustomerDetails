using Microsoft.EntityFrameworkCore;

namespace CustomerDetails.Models
{
    public class CustomerDbContext : DbContext
    {
        public CustomerDbContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<Customer> Customers { get; set; }
    }
}
