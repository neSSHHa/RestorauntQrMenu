using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Models.Models;


namespace DataAccess.Data
{
    public class ApplicationDbContext : Microsoft.AspNetCore.Identity.EntityFrameworkCore.IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }


        public DbSet<Card> Cards { get; set; }
        public DbSet<Models.Models.Type> Types { get; set; }
        public DbSet<ApplicationUser> Users { get; set; }

    }
}
