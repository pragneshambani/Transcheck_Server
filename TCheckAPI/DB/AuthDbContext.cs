using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using TCheckAPI.Models;

namespace TCheckAPI.DB
{
    public class AuthDbContext : IdentityDbContext<ApplicationUser>
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options)
    : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Enable SQL logging
                optionsBuilder.LogTo(Console.WriteLine);  // or use ILogger
            }

            base.OnConfiguring(optionsBuilder);
        }

    }
}
