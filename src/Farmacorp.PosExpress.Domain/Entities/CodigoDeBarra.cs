

namespace Farmacorp.PosExpress.Domain.Entities
{
    public class CodigoDeBarra
    {

        public Guid Id { get; private set; } = Guid.NewGuid();

        public string CodigoUnico { get; private set; } = null!;

        public Guid ProductoId { get; private set; }

        public Producto Producto { get; private set; } = null!;

        private CodigoDeBarra() { }

        public CodigoDeBarra(string codigoUnico, Guid productoId)
        {

            CodigoUnico = codigoUnico;

            ProductoId = productoId;


        }
    }
}