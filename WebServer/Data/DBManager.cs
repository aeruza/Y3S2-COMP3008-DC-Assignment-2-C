using Microsoft.EntityFrameworkCore;
using SharedLibrary;
using System.Reflection.Emit;
using WebServer.Models;

/**
Drop-Database
Remove-Migration
Add-Migration InitialCreate
Update-Database
 */

namespace WebServer.Data
{
    public class DBManager : DbContext
    {
        private const int numberOfClients = 20;

        public DbSet<Client> Clients { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(@"Data Source = Clients.db");

        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);
        }
    }
}
