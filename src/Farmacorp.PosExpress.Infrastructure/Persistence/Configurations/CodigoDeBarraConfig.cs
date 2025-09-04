using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Farmacorp.PosExpress.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Farmacorp.PosExpress.Infrastructure.Persistence.Configurations
{
    public class CodigoDeBarraConfig : IEntityTypeConfiguration<CodigoDeBarra>
    {
        public void Configure(EntityTypeBuilder<CodigoDeBarra> b)
        {
            b.ToTable("CodigoDeBarras");

            b.HasKey(x => x.Id);

            b.Property(x => x.CodigoUnico).IsRequired().HasMaxLength(32);

            b.HasIndex(x => x.CodigoUnico).IsUnique();
            b.Property(x => x.ProductoId).IsRequired();
        }


    }
}