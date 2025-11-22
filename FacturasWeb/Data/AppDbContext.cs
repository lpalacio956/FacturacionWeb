using FacturasWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace FacturasWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Empleado> Empleados { get; set; }
    }
}