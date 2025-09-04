using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Farmacorp.PosExpress.Domain.Entities
{
    public class Producto
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string CodigoUnico { get; private set; } = null!;

        public string Nombre { get; private set; } = null!;

        public decimal Costo { get; private set; }

        public decimal Precio { get; private set; }

        public int Stock { get; private set; }

        public ICollection<Categoria> Categorias { get; } = new Collection<Categoria>();

        public ICollection<CodigoDeBarra> codigoDeBarras { get; } = new Collection<CodigoDeBarra>();

        private Producto() { }
        public Producto(string codigoUnico, string nombre, decimal costo, decimal precio, int stock)
        {
            CodigoUnico = codigoUnico;
            Nombre = nombre;
            Costo = costo;
            Precio = precio;
            Stock = stock;

        }

        public void cambiarPrecio(decimal nuevoPrecio)
        {
            if (nuevoPrecio < 0) throw new ArgumentOutOfRangeException(nameof(nuevoPrecio));
            Precio = decimal.Round(nuevoPrecio, 2);
        }
        public void reducirStock(int cantidad)
        {
            if (cantidad <= 0) throw new ArgumentOutOfRangeException(nameof(cantidad));
            if (Stock < cantidad) throw new InvalidOperationException("Stock insuficiente.");
            Stock -= cantidad;
        }
        public void IncrementarStock(int cantidad)
        {

            if (cantidad <= 0) throw new ArgumentOutOfRangeException(nameof(cantidad));
            Stock += cantidad;
        }


    }
}