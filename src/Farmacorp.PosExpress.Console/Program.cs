using Farmacorp.PosExpress.Application.Abstractions;
using Farmacorp.PosExpress.Application.DTOs;
using Farmacorp.PosExpress.Application.Services;
using Farmacorp.PosExpress.Domain.Common;
using Farmacorp.PosExpress.Infrastructure.Persistence;
using Farmacorp.PosExpress.Infrastructure.Repositories;
using Farmacorp.PosExpress.Infrastructure.Services;
using Farmacorp.PosExpress.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var connectionString = config.GetConnectionString("DefaultConnection");
Console.WriteLine($"Cadena de conexión: {connectionString}");

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddDbContext<PosExpressDbContext>(opt => opt.UseSqlServer(connectionString));

builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ICodigoDeBarraRepository, CodigoDeBarraRepository>();
builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();

builder.Services.AddSingleton<IReglasDeNegocioProveedor, ReglasDeNegocioProveedor>();
builder.Services.AddSingleton<IGeneradorCodigoUnico, GeneradorCodigoUnico>();

builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IVentaService, VentaService>();

var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PosExpressDbContext>();
    await db.Database.MigrateAsync();
}


await EjecutarMenuAsync(host.Services);

static async Task EjecutarMenuAsync(IServiceProvider services)
{
    var reglas = services.GetRequiredService<IReglasDeNegocioProveedor>();

    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("=== FARMACORP POS EXPRESS ===");
        Console.WriteLine($"Modo actual: {reglas.ModoActual}");
        Console.WriteLine("1) Registrar Producto ERP");
        Console.WriteLine("2) Asignar Código de Barras");
        Console.WriteLine("3) Asignar Categoría a Producto");
        Console.WriteLine("4) Registrar Venta (único producto)");
        Console.WriteLine("5) Activar Modo GanaMax");
        Console.WriteLine("6) Volver a Modo Base");
        Console.WriteLine("0) Salir");
        Console.Write("Opción: ");
        var op = Console.ReadLine();

        try
        {
            switch (op)
            {
                case "1":
                    await RegistrarProductoAsync(services);
                    break;
                case "2":
                    await AsignarCodigoDeBarraAsync(services);
                    break;
                case "3":
                    await AsignarCategoriaAsync(services);
                    break;
                case "4":
                    await RegistrarVentaAsync(services);
                    break;
                case "5":
                    reglas.ElegirModo(ModoNegocio.GanaMax);
                    Console.WriteLine(">> Modo GanaMax ACTIVADO (reglas actualizadas).");
                    break;
                case "6":
                    reglas.ElegirModo(ModoNegocio.Base);
                    Console.WriteLine(">> Modo Base ACTIVADO (reglas originales).");
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
        }
    }
}

static async Task RegistrarProductoAsync(IServiceProvider sp)
{
    var svc = sp.GetRequiredService<IProductoService>();
    Console.Write("Nombre: ");
    var nombre = Console.ReadLine() ?? string.Empty;
    Console.Write("Costo: ");
    var costo = decimal.Parse(Console.ReadLine() ?? "0");
    Console.Write("Stock Inicial: ");
    var stock = int.Parse(Console.ReadLine() ?? "0");

    var id = await svc.RegistrarProductoAsync(new RegistrarProductoRequest(nombre, costo, stock));
    Console.WriteLine($">> Producto registrado con Id: {id}");
}

static async Task AsignarCodigoDeBarraAsync(IServiceProvider sp)
{
    var svc = sp.GetRequiredService<IProductoService>();
    Console.Write("ProductoId (GUID): ");
    var id = Guid.Parse(Console.ReadLine() ?? string.Empty);

    var codigo = await svc.AsignarCodigoDeBarraAsync(new AsignarCodigoDeBarraRequest(id));
    Console.WriteLine($">> Código de Barras asignado: {codigo}");
}


static async Task AsignarCategoriaAsync(IServiceProvider sp)
{
    var svc = sp.GetRequiredService<IProductoService>();
    Console.Write("ProductoId (GUID): ");
    var id = Guid.Parse(Console.ReadLine() ?? string.Empty);
    Console.Write("Nombre de Categoría: ");
    var cat = Console.ReadLine() ?? string.Empty;

    await svc.AsignarCategoriaAsync(new AsignarCategoriaRequest(id, cat));
    Console.WriteLine($">> Categoría asignada.");
}

static async Task RegistrarVentaAsync(IServiceProvider sp)
{
    var svc = sp.GetRequiredService<IVentaService>();
    Console.Write("ProductoId (GUID): ");
    var id = Guid.Parse(Console.ReadLine() ?? string.Empty);
    Console.Write("Cantidad: ");
    var cantidad = int.Parse(Console.ReadLine() ?? "1");

    var ventaId = await svc.RegistrarVentaAsync(new RegistrarVentaRequest(id, cantidad));
    Console.WriteLine($">> Venta registrada con Id: {ventaId}");
}