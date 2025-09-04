using Farmacorp.PosExpress.Application.Abstractions;
using Farmacorp.PosExpress.Domain.Entities;
using Farmacorp.PosExpress.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Farmacorp.PosExpress.Infrastructure.Repositories;

public sealed class ProductoRepository : IProductoRepository
{
    private readonly PosExpressDbContext _db;
    public ProductoRepository(PosExpressDbContext db) => _db = db;

    public async Task AddAsync(Producto producto, CancellationToken ct = default)
        => await _db.Productos.AddAsync(producto, ct);

    public Task<Producto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Productos.Include(p => p.Categorias).Include(p => p.codigoDeBarras).FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Producto?> GetByCodigoUnico(string codigoUnico, CancellationToken ct = default)
        => _db.Productos.FirstOrDefaultAsync(p => p.CodigoUnico == codigoUnico, ct);

    public Task<bool> ExisteNombreAsync(string nombre, CancellationToken ct = default)
        => _db.Productos.AnyAsync(p => p.Nombre == nombre, ct);

    public async Task<int> GetContadorCategoriaAsync(Guid productoId, CancellationToken ct = default)
        => await _db.Productos.Where(p => p.Id == productoId).Select(p => p.Categorias.Count).FirstAsync(ct);
}

public sealed class CategoriaRepository : ICategoriaRepository
{
    private readonly PosExpressDbContext _db;
    public CategoriaRepository(PosExpressDbContext db) => _db = db;

    public Task<Categoria?> GetByNombreAsync(string nombre, CancellationToken ct = default)
        => _db.Categorias.FirstOrDefaultAsync(c => c.Nombre == nombre, ct);

    public async Task AddAsync(Categoria categoria, CancellationToken ct = default)
        => await _db.Categorias.AddAsync(categoria, ct);

    public async Task AsignarAsync(Producto producto, Categoria categoria, CancellationToken ct = default)
    {
        if (_db.Entry(producto).State == EntityState.Detached) _db.Productos.Attach(producto);
        if (_db.Entry(categoria).State == EntityState.Detached) _db.Categorias.Attach(categoria);

        if (!producto.Categorias.Any(c => c.Id == categoria.Id))
            producto.Categorias.Add(categoria);

        await Task.CompletedTask;
    }
}

public sealed class CodigoDeBarraRepository : ICodigoDeBarraRepository
{
    private readonly PosExpressDbContext _db;
    public CodigoDeBarraRepository(PosExpressDbContext db) => _db = db;

    public async Task Addasync(CodigoDeBarra codigoDeBarra, CancellationToken ct = default)
        => await _db.CodigosDeBarras.AddAsync(codigoDeBarra, ct);

    public Task<bool> ExisteCodigoDeBarra(string codigoUnico, CancellationToken ct = default)
        => _db.CodigosDeBarras.AnyAsync(b => b.CodigoUnico == codigoUnico, ct);
}

public sealed class VentaRepository : IVentaRepository
{
    private readonly PosExpressDbContext _db;
    public VentaRepository(PosExpressDbContext db) => _db = db;

    public async Task AddAsync(Venta venta, CancellationToken ct = default)
        => await _db.Ventas.AddAsync(venta, ct);
}
