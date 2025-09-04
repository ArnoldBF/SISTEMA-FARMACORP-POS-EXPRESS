

using Farmacorp.PosExpress.Application.Abstractions;
using Farmacorp.PosExpress.Application.DTOs;
using Farmacorp.PosExpress.Domain.Common;
using Farmacorp.PosExpress.Domain.Entities;

namespace Farmacorp.PosExpress.Application.Services
{

    public interface IProductoService
    {
        Task<Guid> RegistrarProductoAsync(RegistrarProductoRequest request, CancellationToken ct = default);
        Task<string> AsignarCodigoDeBarraAsync(AsignarCodigoDeBarraRequest request, CancellationToken ct = default);

        Task AsignarCategoriaAsync(AsignarCategoriaRequest request, CancellationToken ct = default);


    }
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productos;

        private readonly ICategoriaRepository _categorias;

        private readonly ICodigoDeBarraRepository _codigoBarras;

        private readonly IUnitOfWork _uow;

        private readonly IReglasDeNegocioProveedor _reglasProveedor;

        private readonly IGeneradorCodigoUnico _generadorCod;



        public ProductoService(
            IProductoRepository productos,
            ICategoriaRepository categorias,
            ICodigoDeBarraRepository codigoDeBarras,
            IUnitOfWork uow,
            IReglasDeNegocioProveedor reglasProveedor,
            IGeneradorCodigoUnico generadorCodigo
            )
        {
            _productos = productos;
            _categorias = categorias;
            _codigoBarras = codigoDeBarras;
            _uow = uow;
            _reglasProveedor = reglasProveedor;
            _generadorCod = generadorCodigo;
        }

        public async Task AsignarCategoriaAsync(AsignarCategoriaRequest request, CancellationToken ct = default)
        {
            var producto = await _productos.GetByIdAsync(request.ProductoId, ct) ?? throw new InvalidOperationException("Producto no encontrado");
            var nombre = request.CategoriaName.Trim();
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre de categoria es requerido.");

            var categoria = await _categorias.GetByNombreAsync(nombre, ct);
            if (categoria is null)
            {
                categoria = new Categoria(nombre);
                await _categorias.AddAsync(categoria, ct);
            }

            await _categorias.AsignarAsync(producto, categoria, ct);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task<string> AsignarCodigoDeBarraAsync(AsignarCodigoDeBarraRequest request, CancellationToken ct = default)
        {
            var producto = await _productos.GetByIdAsync(request.ProductoId, ct) ?? throw new InvalidOperationException("Producto no encontrado.");

            var codigo = _generadorCod.NuevoCodigoBarra();

            var codigoBarra = new CodigoDeBarra(codigo, producto.Id);
            await _codigoBarras.Addasync(codigoBarra, ct);
            await _uow.SaveChangesAsync(ct);

            return codigo;
        }

        public async Task<Guid> RegistrarProductoAsync(RegistrarProductoRequest request, CancellationToken ct = default)
        {

            if (request.Costo < 0) throw new ArgumentOutOfRangeException(nameof(request.Costo));
            if (request.Stock < 0) throw new ArgumentOutOfRangeException(nameof(request.Stock));
            if (string.IsNullOrWhiteSpace(request.Nombre)) throw new ArgumentException("Nombre requerido.", nameof(request.Nombre));

            var codigoUnico = _generadorCod.NuevoCodigoProducto();
            var precio = _reglasProveedor.Reglas.CacularPrecio(request.Costo);

            var producto = new Producto(codigoUnico, request.Nombre.Trim(), request.Costo, precio, request.Stock);
            await _productos.AddAsync(producto, ct);
            await _uow.SaveChangesAsync(ct);
            return producto.Id;


        }
    }
}