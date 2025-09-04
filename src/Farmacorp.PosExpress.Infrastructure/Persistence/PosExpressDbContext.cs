using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Farmacorp.PosExpress.Domain.Entities;
using Farmacorp.PosExpress.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Farmacorp.PosExpress.Infrastructure.Persistence
{
    public class PosExpressDbContext : DbContext
    {
        public PosExpressDbContext(DbContextOptions<PosExpressDbContext> options) : base(options) { }

        public DbSet<Producto> Productos => Set<Producto>();

        public DbSet<Categoria> Categorias => Set<Categoria>();

        public DbSet<CodigoDeBarra> CodigosDeBarras => Set<CodigoDeBarra>();

        public DbSet<Venta> Ventas => Set<Venta>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ProductoConfig());
            modelBuilder.ApplyConfiguration(new CategoriaConfig());
            modelBuilder.ApplyConfiguration(new CodigoDeBarraConfig());
            modelBuilder.ApplyConfiguration(new VentaConfig());
        }

    }
}




