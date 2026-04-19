using E_Commerce.Domain.Entites;
using E_Commerce.Persistence.Data.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.Dbcontexts
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductConfigurations).Assembly);
        }

        public DbSet<Product> products { get; set; }
        public DbSet<ProductType> types { get; set; }
        public DbSet<ProductBrand> brands { get; set; }
    }
}
