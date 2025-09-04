

namespace Farmacorp.PosExpress.Application.DTOs
{

    public record RegistrarProductoRequest(string Nombre, decimal Costo, int Stock);
    public record AsignarCodigoDeBarraRequest(Guid ProductoId);

    public record AsignarCategoriaRequest(Guid ProductoId, string CategoriaName);

    public record RegistrarVentaRequest(Guid ProductoId, int Cantidad);

    public record CambiarModoRequest(bool UsarGanaMax);




}