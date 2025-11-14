using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class AppDBContext: DbContext
    {
        public DbSet<Producto> Productos => Set<Producto>();
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
    }
}
