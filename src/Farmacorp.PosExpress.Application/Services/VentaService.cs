

using Farmacorp.PosExpress.Application.Abstractions;
using Farmacorp.PosExpress.Application.DTOs;
using Farmacorp.PosExpress.Domain.Entities;

namespace Farmacorp.PosExpress.Application.Services
{

    public interface IVentaService
    {
        Task<Guid> RegistrarVentaAsync(RegistrarVentaRequest request, CancellationToken ct = default);
    }
    public class VentaService : IVentaService
    {

        private readonly IProductoRepository _productos;
        private readonly IVentaRepository _ventas;

        private readonly IUnitOfWork _uow;

        private readonly IReglasDeNegocioProveedor _reglasProveedor;

        public VentaService(
            IProductoRepository productos,
            IVentaRepository ventas,
            IUnitOfWork uow,
            IReglasDeNegocioProveedor reglasProveedor
        )
        {
            _productos = productos;
            _ventas = ventas;
            _uow = uow;
            _reglasProveedor = reglasProveedor;

        }
        public async Task<Guid> RegistrarVentaAsync(RegistrarVentaRequest request, CancellationToken ct = default)
        {

            var producto = await _productos.GetByIdAsync(request.ProductoId, ct) ?? throw new InvalidOperationException("Producto no encontrado.");
            var cantidad = request.Cantidad;
            var reglas = _reglasProveedor.Reglas;

            if (!reglas.SePuedeVender(producto.Stock, cantidad, out var razon)) throw new InvalidOperationException(razon);

            var categoriaContador = await _productos.GetContadorCategoriaAsync(producto.Id, ct);
            var descuentoPorcentaje = reglas.DescontarPorcentajePorcontadorCategoria(categoriaContador);

            var venta = new Venta(producto.Id, producto.CodigoUnico, cantidad, producto.Precio, descuentoPorcentaje);

            producto.reducirStock(cantidad);

            await _ventas.AddAsync(venta, ct);
            await _uow.SaveChangesAsync(ct);
            return venta.Id;

        }
    }
}