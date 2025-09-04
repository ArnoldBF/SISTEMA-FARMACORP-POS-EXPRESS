

using Microsoft.VisualBasic;

namespace Farmacorp.PosExpress.Domain.Entities
{
    public class Venta
    {

        public Guid Id { get; private set; } = Guid.NewGuid();

        public Guid ProductoId { get; private set; }

        public string CodigoUnicoProducto { get; private set; } = null!;

        public int Cantidad { get; private set; }

        public decimal PrecioUnitario { get; private set; }

        public decimal DescontarPorcentaje { get; private set; }

        public decimal Total { get; private set; }

        public DateTime Fecha { get; private set; }

        private Venta() { }

        public Venta(Guid productoId, string codigoUnicoProducto, int cantidad, decimal precioUnitario, decimal descontarPorcentaje)
        {

            ProductoId = productoId;
            CodigoUnicoProducto = codigoUnicoProducto;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
            DescontarPorcentaje = descontarPorcentaje;

            var bruto = precioUnitario * cantidad;

            var descuento = decimal.Round(bruto * descontarPorcentaje, 2);

            Total = decimal.Round(bruto - descuento, 2);

            Fecha = DateTime.UtcNow;


        }

    }
}