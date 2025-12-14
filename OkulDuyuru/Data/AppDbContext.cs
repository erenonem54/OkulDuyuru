using Microsoft.EntityFrameworkCore;
using OkulDuyuru.Models;

namespace OkulDuyuru.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Duyuru> Duyurular => Set<Duyuru>();
    }
}