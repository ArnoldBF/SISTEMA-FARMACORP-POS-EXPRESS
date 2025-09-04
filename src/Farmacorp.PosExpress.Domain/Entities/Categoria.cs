using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Farmacorp.PosExpress.Domain.Entities
{
    public class Categoria
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public string Nombre { get; private set; } = null!;

        public ICollection<Producto> Productos { get; } = new Collection<Producto>();

        private Categoria() { }

        public Categoria(string nombre) => Nombre = nombre;
    }
}