using BankingApplicationDI.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Data;
using System.Data.Common;
using System.Linq.Expressions;
namespace BankingApplicationDI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            try
            {
                modelBuilder.Entity<AccountHolderDetails>()
                    .Property(a => a.AccountNumber)
                    .UseIdentityColumn(1001, 1);  // Ensures the database generates it
            }
            catch (MissingPrimaryKeyException ex)
            {
               throw new Exception(ex.InnerException?.Message);
            }
        }

        

            public DbSet<AccountHolderDetails> AccountHolderDetails { get; set; }
        
            
    }
}
