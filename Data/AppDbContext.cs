using Microsoft.EntityFrameworkCore;
using BankMvcApp.Models;

namespace BankMvcApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<AppUser> Users { get; set; }
    }
}