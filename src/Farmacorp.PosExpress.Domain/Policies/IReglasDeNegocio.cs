
namespace Farmacorp.PosExpress.Domain.Policies
{
    public interface IReglasDeNegocio
    {

        decimal CacularPrecio(decimal costo);

        decimal DescontarPorcentajePorcontadorCategoria(int contadorCategoria);

        bool SePuedeVender(int stockActual, int cantidad, out string? razon);

    }
}