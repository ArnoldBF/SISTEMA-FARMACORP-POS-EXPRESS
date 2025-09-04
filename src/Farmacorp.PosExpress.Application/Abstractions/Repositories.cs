
using Farmacorp.PosExpress.Domain.Entities;

namespace Farmacorp.PosExpress.Application.Abstractions
{
    public interface IProductoRepository
    {

        Task<Producto?> GetByIdAsync(Guid id, CancellationToken ct = default);

        Task<Producto?> GetByCodigoUnico(string codigoUnico, CancellationToken ct = default);

        Task AddAsync(Producto producto, CancellationToken ct = default);

        Task<bool> ExisteNombreAsync(string nombre, CancellationToken ct = default);

        Task<int> GetContadorCategoriaAsync(Guid productoId, CancellationToken ct = default);

    }

    public interface ICategoriaRepository
    {
        Task<Categoria?> GetByNombreAsync(string nombre, CancellationToken ct = default);
        Task AddAsync(Categoria categoria, CancellationToken ct = default);

        Task AsignarAsync(Producto producto, Categoria categoria, CancellationToken ct = default);
    }

    public interface ICodigoDeBarraRepository
    {
        Task Addasync(CodigoDeBarra codigoDeBarra, CancellationToken ct = default);
        Task<bool> ExisteCodigoDeBarra(string codigoUnico, CancellationToken ct = default);

    }

    public interface IVentaRepository
    {
        Task AddAsync(Venta venta, CancellationToken ct = default);
    }

}