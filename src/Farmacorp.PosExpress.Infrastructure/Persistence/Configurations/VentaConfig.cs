using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Farmacorp.PosExpress.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Farmacorp.PosExpress.Infrastructure.Persistence.Configurations
{
    public class VentaConfig : IEntityTypeConfiguration<Venta>
    {
        public void Configure(EntityTypeBuilder<Venta> b)
        {
            b.ToTable("Ventas");
            b.HasKey(x => x.Id);
            b.Property(x => x.ProductoId).IsRequired();
            b.Property(x => x.CodigoUnicoProducto).IsRequired().HasMaxLength(32);

            b.Property(x => x.Cantidad).IsRequired();
            b.Property(x => x.PrecioUnitario).HasColumnType("decimal(18,2)");
            b.Property(x => x.DescontarPorcentaje).HasColumnType("decimal(5,4)");

            b.Property(x => x.Total).HasColumnType("decimal(18,2)");
            b.Property(x => x.Fecha).IsRequired();

        }
    }
}