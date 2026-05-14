using Microsoft.EntityFrameworkCore;
using PortFolio.Models;

namespace PortFolio.Data
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) 
        {
        }
        public DbSet<DataModal> DataModals { get; set; }
    }
}
