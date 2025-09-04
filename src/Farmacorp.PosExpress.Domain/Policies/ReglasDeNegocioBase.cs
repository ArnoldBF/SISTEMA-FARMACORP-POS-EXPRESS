
namespace Farmacorp.PosExpress.Domain.Policies
{
    public class ReglasDeNegocioBase : IReglasDeNegocio
    {

        public decimal CacularPrecio(decimal costo) => decimal.Round(costo * 1.5m, 2);

        public decimal DescontarPorcentajePorcontadorCategoria(int contadorCategoria) => contadorCategoria == 1 ? 0.30m : 0m;

        public bool SePuedeVender(int stockActual, int cantidad, out string? razon)
        {

            if (cantidad <= 0) { razon = "Cantidad invalida."; return false; }
            if (stockActual < cantidad) { razon = "Stock insuficiente"; return false; }
            razon = null;
            return true;
        }

    }
}