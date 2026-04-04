using CargoVerse.Backend.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoVerse.Backend.Persistance
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            Database.Migrate();
        }
        public DbSet<ClientModel> Clients { get; set; }
    }
}
