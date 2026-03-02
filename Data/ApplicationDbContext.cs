using Microsoft.EntityFrameworkCore;

namespace MVC_injection.Data
{
    public class ApplicationDbContext:DbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<MVC_injection.Models.Property> Properties { get; set; }
        public DbSet<MVC_injection.Models.Tenant> Tenants { get; set; }
    }
}
