

namespace Farmacorp.PosExpress.Domain.Policies
{
    public class ReglasDeNegocioGanaMax : IReglasDeNegocio
    {
        public decimal CacularPrecio(decimal costo) => decimal.Round(costo * 1.8m, 2);

        public decimal DescontarPorcentajePorcontadorCategoria(int contadorCategoria) => contadorCategoria == 1 ? 0.10m : 0m;

        public bool SePuedeVender(int stockActual, int cantidad, out string? razon)
        {
            if (cantidad <= 0) { razon = "Cantidad invalidad."; return false; }
            if (stockActual < cantidad) { razon = "Stock insuficiente."; return false; }
            var restante = stockActual - cantidad;

            if (restante <= 10) { razon = "En GanaMax, el stock post-venta debe quedar >10"; return false; }

            razon = null;
            return true;

        }

    }
}