using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Farmacorp.PosExpress.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Farmacorp.PosExpress.Infrastructure.Persistence.Configurations
{
    public class ProductoConfig : IEntityTypeConfiguration<Producto>
    {

        public void Configure(EntityTypeBuilder<Producto> b)
        {

            b.ToTable("Productos");
            b.HasKey(p => p.Id);
            b.Property(p => p.CodigoUnico).IsRequired().HasMaxLength(32);

            b.HasIndex(p => p.CodigoUnico).IsUnique();
            b.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
            b.HasIndex(p => p.Nombre).IsUnique();
            b.Property(p => p.Costo).HasColumnType("decimal(18,2)");
            b.Property(p => p.Precio).HasColumnType("decimal(18,2)");
            b.Property(p => p.Stock).IsRequired();


            b.HasMany(p => p.Categorias)
            .WithMany(c => c.Productos)
            .UsingEntity(j =>
            {

                j.ToTable("ProductoCategorias");
                j.HasOne(typeof(Categoria)).WithMany().HasForeignKey("CategoriasId");
                j.HasOne(typeof(Producto)).WithMany().HasForeignKey("ProductosId");

            });

            b.HasMany(p => p.codigoDeBarras)
            .WithOne(bc => bc.Producto)
            .HasForeignKey(bc => bc.ProductoId)
            .OnDelete(DeleteBehavior.Cascade);

        }

      
    }
}