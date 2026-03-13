using Microsoft.EntityFrameworkCore;
using System.IO;
using heh1488.models;
namespace heh1488.service
{
    internal class connect : DbContext
    {
        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<PartnerProducts> PartnerProductz { get; set; }
        public DbSet<Partners> Partnerz { get; set; }
        public DbSet<Products> Productz { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\dabe.db"));
            optionsBuilder.UseSqlite($"Data source = {dbPath}");
        }
    }
}
