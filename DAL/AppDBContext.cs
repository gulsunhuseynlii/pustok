using Microsoft.EntityFrameworkCore;
using Pustok.Models;

namespace Pustok.DAL
{
    public class AppDBContext:DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
        DbSet<Slide> Slides { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
