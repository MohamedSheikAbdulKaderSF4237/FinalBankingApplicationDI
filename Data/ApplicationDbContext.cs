using BankingApplicationDI.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
namespace BankingApplicationDI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }
            protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AccountHolderDetails>()
                .Property(a => a.AccountNumber)
                .UseIdentityColumn(1001, 1);  // Ensures the database generates it
        }

        

            public DbSet<AccountHolderDetails> AccountHolderDetails { get; set; }
        
            
    }
}
