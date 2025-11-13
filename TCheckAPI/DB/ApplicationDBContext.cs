using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using TCheckAPI.Models;

namespace TCheckAPI.DB
{
    public class ApplicationDbContext : DbContext
    {

        public DbSet<RegularExpression> RegularExpressions { get; set; }


        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.HasDefaultContainer("AppData");
            // Orders container and partition key
            builder.Entity<RegularExpression>()
            .ToContainer("RegularExpressions")
            .HasPartitionKey(o => o.Id)
            .HasNoDiscriminator();


            base.OnModelCreating(builder); // keep identity config
        }
    }
}
