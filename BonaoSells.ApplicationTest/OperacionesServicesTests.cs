using BonaoSells.Application.DTOs;
using BonaoSells.Application.Services;
using BonaoSells.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BonaoSells.ApplicationTest;

public class OperacionesServicesTests
{
    private static BonaoSellsContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<BonaoSellsContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new BonaoSellsContext(options);
    }

    [Fact]
    public async Task ClienteService_CrudCompleto_FuncionaCorrectamente()
    {
        await using var context = CrearContexto();
        var ciudad = await new CiudadService(context).Crear(new CiudadDto { Nombre = "Bonao" });
        var service = new ClienteService(context);

        var creado = await service.Crear(new ClienteDto
        {
            DocumentoIdentidad = "048-0000001-1",
            NombreCompleto = "Carlos Ruiz",
            Email = "carlos@test.com",
            Telefono = "8095550001",
            Direccion = "Calle Principal #1",
            FechaRegistro = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc),
            CiudadId = ciudad.CiudadId
        });
        Assert.True(creado.ClienteId > 0);

        Assert.Single(await service.ObtenerTodos());
        Assert.Equal("Carlos Ruiz", (await service.ObtenerPorId(creado.ClienteId))!.NombreCompleto);
        Assert.Null(await service.ObtenerPorId(9999));

        Assert.True(await service.Actualizar(creado.ClienteId, new ClienteDto
        {
            DocumentoIdentidad = "048-0000001-1",
            NombreCompleto = "Carlos Ruiz Mod",
            Email = "carlos2@test.com",
            Telefono = "8095550002",
            Direccion = "Calle 2",
            FechaRegistro = creado.FechaRegistro,
            CiudadId = ciudad.CiudadId
        }));
        Assert.False(await service.Actualizar(9999, new ClienteDto { NombreCompleto = "X" }));
        Assert.Equal("Carlos Ruiz Mod", (await service.ObtenerPorId(creado.ClienteId))!.NombreCompleto);

        Assert.True(await service.Eliminar(creado.ClienteId));
        Assert.False(await service.Eliminar(creado.ClienteId));
    }

    [Fact]
    public async Task ProveedorYEmpleadoService_CrudCompleto_FuncionaCorrectamente()
    {
        await using var context = CrearContexto();
        var provService = new ProveedorService(context);
        var empService = new EmpleadoService(context);

        var prov = await provService.Crear(new ProveedorDto
        {
            NombreEmpresa = "TechSupply SRL",
            ContactoNombre = "María",
            Telefono = "8095551111",
            Email = "ventas@techsupply.do",
            Direccion = "Av. Duarte"
        });
        Assert.True(prov.ProveedorId > 0);
        Assert.Single(await provService.ObtenerTodos());
        Assert.Equal("TechSupply SRL", (await provService.ObtenerPorId(prov.ProveedorId))!.NombreEmpresa);
        Assert.Null(await provService.ObtenerPorId(9999));

        Assert.True(await provService.Actualizar(prov.ProveedorId, new ProveedorDto
        {
            NombreEmpresa = "TechSupply RD",
            ContactoNombre = "María",
            Telefono = "8095552222",
            Email = "info@techsupply.do",
            Direccion = "Av. Independencia"
        }));
        Assert.False(await provService.Actualizar(9999, new ProveedorDto { NombreEmpresa = "X" }));
        Assert.Equal("TechSupply RD", (await provService.ObtenerPorId(prov.ProveedorId))!.NombreEmpresa);

        var emp = await empService.Crear(new EmpleadoDto
        {
            Nombre = "Luis",
            Apellido = "Mora",
            Cargo = "Almacén",
            Email = "luis@bonaosells.com",
            Telefono = "8095553333",
            FechaContratacion = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc)
        });
        Assert.True(emp.EmpleadoId > 0);
        Assert.Single(await empService.ObtenerTodos());
        Assert.Equal("Luis", (await empService.ObtenerPorId(emp.EmpleadoId))!.Nombre);
        Assert.Null(await empService.ObtenerPorId(9999));

        Assert.True(await empService.Actualizar(emp.EmpleadoId, new EmpleadoDto
        {
            Nombre = "Luis",
            Apellido = "Mora Peña",
            Cargo = "Supervisor",
            Email = "luis@bonaosells.com",
            Telefono = "8095554444",
            FechaContratacion = emp.FechaContratacion
        }));
        Assert.False(await empService.Actualizar(9999, new EmpleadoDto { Nombre = "X" }));
        Assert.Equal("Supervisor", (await empService.ObtenerPorId(emp.EmpleadoId))!.Cargo);

        Assert.True(await empService.Eliminar(emp.EmpleadoId));
        Assert.False(await empService.Eliminar(emp.EmpleadoId));

        Assert.True(await provService.Eliminar(prov.ProveedorId));
        Assert.False(await provService.Eliminar(prov.ProveedorId));
    }

    [Fact]
    public async Task CompraYCompraDetalleService_CrudCompleto_FuncionaCorrectamente()
    {
        await using var context = CrearContexto();
        var compraService = new CompraService(context);
        var detalleService = new CompraDetalleService(context);

        var compra = await compraService.Crear(new CompraDto
        {
            ProveedorId = 1,
            EmpleadoId = 1,
            Fecha = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
            Total = 1500m,
            Estado = "Completada"
        });
        Assert.True(compra.CompraId > 0);
        Assert.Single(await compraService.ObtenerTodas());
        Assert.Equal("Completada", (await compraService.ObtenerPorId(compra.CompraId))!.Estado);
        Assert.Null(await compraService.ObtenerPorId(9999));

        Assert.True(await compraService.Actualizar(compra.CompraId, new CompraDto
        {
            ProveedorId = 1,
            EmpleadoId = 1,
            Fecha = compra.Fecha,
            Total = 1800m,
            Estado = "Pagada"
        }));
        Assert.False(await compraService.Actualizar(9999, new CompraDto { Estado = "X" }));
        Assert.Equal(1800m, (await compraService.ObtenerPorId(compra.CompraId))!.Total);

        var detalle = await detalleService.Crear(new CompraDetalleDto
        {
            CompraId = compra.CompraId,
            ProductoId = 1,
            Cantidad = 3,
            CostoUnitario = 600m,
            Subtotal = 1800m
        });
        Assert.True(detalle.CompraDetalleId > 0);
        Assert.Single(await detalleService.ObtenerTodos());
        Assert.Equal(3, (await detalleService.ObtenerPorId(detalle.CompraDetalleId))!.Cantidad);
        Assert.Null(await detalleService.ObtenerPorId(9999));

        Assert.True(await detalleService.Actualizar(detalle.CompraDetalleId, new CompraDetalleDto
        {
            CompraId = compra.CompraId,
            ProductoId = 1,
            Cantidad = 4,
            CostoUnitario = 500m,
            Subtotal = 2000m
        }));
        Assert.False(await detalleService.Actualizar(9999, new CompraDetalleDto()));
        Assert.Equal(2000m, (await detalleService.ObtenerPorId(detalle.CompraDetalleId))!.Subtotal);

        Assert.True(await detalleService.Eliminar(detalle.CompraDetalleId));
        Assert.False(await detalleService.Eliminar(detalle.CompraDetalleId));

        Assert.True(await compraService.Eliminar(compra.CompraId));
        Assert.False(await compraService.Eliminar(compra.CompraId));
    }

    [Fact]
    public async Task VentaYVentaDetalleService_CrudCompleto_FuncionaCorrectamente()
    {
        await using var context = CrearContexto();
        var ventaService = new VentaService(context);
        var detalleService = new VentaDetalleService(context);

        var venta = await ventaService.Crear(new VentaDto
        {
            ClienteId = 1,
            EmpleadoId = 1,
            Fecha = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Utc),
            Subtotal = 1000m,
            Itbis = 180m,
            Total = 1180m,
            ComprobanteFiscal = "B0100000001",
            MetodoPagoId = 1
        });
        Assert.True(venta.VentaId > 0);
        Assert.Single(await ventaService.ObtenerTodas());
        Assert.Equal("B0100000001", (await ventaService.ObtenerPorId(venta.VentaId))!.ComprobanteFiscal);
        Assert.Null(await ventaService.ObtenerPorId(9999));

        Assert.True(await ventaService.Actualizar(venta.VentaId, new VentaDto
        {
            ClienteId = 1,
            EmpleadoId = 1,
            Fecha = venta.Fecha,
            Subtotal = 2000m,
            Itbis = 360m,
            Total = 2360m,
            ComprobanteFiscal = "B0100000002",
            MetodoPagoId = 1
        }));
        Assert.False(await ventaService.Actualizar(9999, new VentaDto()));
        Assert.Equal(2360m, (await ventaService.ObtenerPorId(venta.VentaId))!.Total);

        var detalle = await detalleService.Crear(new VentaDetalleDto
        {
            VentaId = venta.VentaId,
            ProductoId = 1,
            Cantidad = 2,
            Precio = 1000m,
            Costo = 700m,
            Itbis = 360m
        });
        Assert.True(detalle.VentaDetalleId > 0);
        Assert.Single(await detalleService.ObtenerTodos());
        Assert.Equal(2, (await detalleService.ObtenerPorId(detalle.VentaDetalleId))!.Cantidad);
        Assert.Null(await detalleService.ObtenerPorId(9999));

        Assert.True(await detalleService.Actualizar(detalle.VentaDetalleId, new VentaDetalleDto
        {
            VentaId = venta.VentaId,
            ProductoId = 1,
            Cantidad = 3,
            Precio = 1000m,
            Costo = 700m,
            Itbis = 540m
        }));
        Assert.False(await detalleService.Actualizar(9999, new VentaDetalleDto()));
        Assert.Equal(3, (await detalleService.ObtenerPorId(detalle.VentaDetalleId))!.Cantidad);

        Assert.True(await detalleService.Eliminar(detalle.VentaDetalleId));
        Assert.False(await detalleService.Eliminar(detalle.VentaDetalleId));

        Assert.True(await ventaService.Eliminar(venta.VentaId));
        Assert.False(await ventaService.Eliminar(venta.VentaId));
    }
}
