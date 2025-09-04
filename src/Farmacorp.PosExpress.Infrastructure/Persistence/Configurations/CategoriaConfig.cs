using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Farmacorp.PosExpress.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Farmacorp.PosExpress.Infrastructure.Persistence.Configurations
{
    public class CategoriaConfig : IEntityTypeConfiguration<Categoria>
    {

        public void Configure(EntityTypeBuilder<Categoria> b)
        {
            b.ToTable("Categorias");

            b.HasKey(c => c.Id);
            b.Property(c => c.Nombre).IsRequired().HasMaxLength(120);
            b.HasIndex(c => c.Nombre).IsUnique();

        }

    }
}