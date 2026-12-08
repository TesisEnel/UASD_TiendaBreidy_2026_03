using BonaoSells.Application.DTOs;
using BonaoSells.Application.Services;
using BonaoSells.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BonaoSells.ApplicationTest;

public class CatalogoServicesTests
{
    private static BonaoSellsContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<BonaoSellsContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new BonaoSellsContext(options);
    }

    [Fact]
    public async Task CategoriaService_CrudCompleto_FuncionaCorrectamente()
    {
        await using var context = CrearContexto();
        var service = new CategoriaService(context);

        var creada = await service.Crear(new CategoriaDto { Nombre = "Laptops", Descripcion = "Portátiles" });
        Assert.True(creada.CategoriaId > 0);

        var todas = await service.ObtenerTodas();
        Assert.Single(todas);

        var obtenida = await service.ObtenerPorId(creada.CategoriaId);
        Assert.NotNull(obtenida);
        Assert.Equal("Laptops", obtenida!.Nombre);
        Assert.Null(await service.ObtenerPorId(9999));

        var actualizada = await service.Actualizar(creada.CategoriaId, new CategoriaDto { Nombre = "Computadoras", Descripcion = "Equipos" });
        Assert.True(actualizada);
        Assert.False(await service.Actualizar(9999, new CategoriaDto { Nombre = "X" }));
        Assert.Equal("Computadoras", (await service.ObtenerPorId(creada.CategoriaId))!.Nombre);

        Assert.True(await service.Eliminar(creada.CategoriaId));
        Assert.False(await service.Eliminar(creada.CategoriaId));
        Assert.Empty(await service.ObtenerTodas());
    }

    [Fact]
    public async Task CiudadService_CrudCompleto_FuncionaCorrectamente()
    {
        await using var context = CrearContexto();
        var service = new CiudadService(context);

        var creada = await service.Crear(new CiudadDto { Nombre = "Bonao" });
        Assert.True(creada.CiudadId > 0);

        Assert.Single(await service.ObtenerTodas());
        Assert.Equal("Bonao", (await service.ObtenerPorId(creada.CiudadId))!.Nombre);
        Assert.Null(await service.ObtenerPorId(9999));

        Assert.True(await service.Actualizar(creada.CiudadId, new CiudadDto { Nombre = "Santiago" }));
        Assert.False(await service.Actualizar(9999, new CiudadDto { Nombre = "X" }));
        Assert.Equal("Santiago", (await service.ObtenerPorId(creada.CiudadId))!.Nombre);

        Assert.True(await service.Eliminar(creada.CiudadId));
        Assert.False(await service.Eliminar(creada.CiudadId));
    }

    [Fact]
    public async Task MarcaService_CrudCompleto_FuncionaCorrectamente()
    {
        await using var context = CrearContexto();
        var service = new MarcaService(context);

        var creada = await service.Crear(new MarcaDto { Nombre = "Dell", PaisOrigen = "USA", SitioWeb = "https://dell.com" });
        Assert.True(creada.MarcaId > 0);

        Assert.Single(await service.ObtenerTodas());
        Assert.Equal("Dell", (await service.ObtenerPorId(creada.MarcaId))!.Nombre);
        Assert.Null(await service.ObtenerPorId(9999));

        Assert.True(await service.Actualizar(creada.MarcaId, new MarcaDto { Nombre = "HP", PaisOrigen = "USA", SitioWeb = "https://hp.com" }));
        Assert.False(await service.Actualizar(9999, new MarcaDto { Nombre = "X" }));
        Assert.Equal("HP", (await service.ObtenerPorId(creada.MarcaId))!.Nombre);

        Assert.True(await service.Eliminar(creada.MarcaId));
        Assert.False(await service.Eliminar(creada.MarcaId));
    }

    [Fact]
    public async Task MetodoPagoService_CrudCompleto_FuncionaCorrectamente()
    {
        await using var context = CrearContexto();
        var service = new MetodoPagoService(context);

        var creado = await service.Crear(new MetodoPagoDto { Nombre = "Efectivo" });
        Assert.True(creado.MetodoPagoId > 0);

        Assert.Single(await service.ObtenerTodos());
        Assert.Equal("Efectivo", (await service.ObtenerPorId(creado.MetodoPagoId))!.Nombre);
        Assert.Null(await service.ObtenerPorId(9999));

        Assert.True(await service.Actualizar(creado.MetodoPagoId, new MetodoPagoDto { Nombre = "Tarjeta" }));
        Assert.False(await service.Actualizar(9999, new MetodoPagoDto { Nombre = "X" }));
        Assert.Equal("Tarjeta", (await service.ObtenerPorId(creado.MetodoPagoId))!.Nombre);

        Assert.True(await service.Eliminar(creado.MetodoPagoId));
        Assert.False(await service.Eliminar(creado.MetodoPagoId));
    }

    [Fact]
    public async Task ProductoYEspecificacionService_CrudCompleto_FuncionaCorrectamente()
    {
        await using var context = CrearContexto();
        var catService = new CategoriaService(context);
        var marcaService = new MarcaService(context);
        var prodService = new ProductoService(context);
        var espService = new EspecificacionTecnicaService(context);

        var cat = await catService.Crear(new CategoriaDto { Nombre = "Monitores" });
        var marca = await marcaService.Crear(new MarcaDto { Nombre = "LG" });

        var prod = await prodService.Crear(new ProductoDto
        {
            CategoriaId = cat.CategoriaId,
            MarcaId = marca.MarcaId,
            Sku = "LG-27-4K",
            Nombre = "Monitor LG 27",
            Descripcion = "UHD",
            Costo = 200m,
            Precio = 300m,
            Stock = 10,
            PuntoReorden = 2,
            Garantia = "12 meses",
            MargenGanancia = 50m,
            Itbis = 54m
        });
        Assert.True(prod.ProductoId > 0);
        Assert.Single(await prodService.ObtenerTodos());
        Assert.Equal("LG-27-4K", (await prodService.ObtenerPorId(prod.ProductoId))!.Sku);
        Assert.Null(await prodService.ObtenerPorId(9999));

        Assert.True(await prodService.Actualizar(prod.ProductoId, new ProductoDto
        {
            CategoriaId = cat.CategoriaId,
            MarcaId = marca.MarcaId,
            Sku = "LG-27-4K-V2",
            Nombre = "Monitor LG 27 Pro",
            Costo = 210m,
            Precio = 320m,
            Stock = 8,
            PuntoReorden = 3
        }));
        Assert.False(await prodService.Actualizar(9999, new ProductoDto { Nombre = "X" }));
        Assert.Equal("Monitor LG 27 Pro", (await prodService.ObtenerPorId(prod.ProductoId))!.Nombre);

        var esp = await espService.Crear(new EspecificacionTecnicaDto
        {
            ProductoId = prod.ProductoId,
            Clave = "Resolución",
            Valor = "3840x2160"
        });
        Assert.True(esp.EspecificacionId > 0);
        Assert.Single(await espService.ObtenerTodas());
        Assert.Equal("Resolución", (await espService.ObtenerPorId(esp.EspecificacionId))!.Clave);
        Assert.Null(await espService.ObtenerPorId(9999));

        Assert.True(await espService.Actualizar(esp.EspecificacionId, new EspecificacionTecnicaDto
        {
            ProductoId = prod.ProductoId,
            Clave = "Panel",
            Valor = "IPS"
        }));
        Assert.False(await espService.Actualizar(9999, new EspecificacionTecnicaDto { Clave = "X", Valor = "Y" }));
        Assert.Equal("IPS", (await espService.ObtenerPorId(esp.EspecificacionId))!.Valor);

        Assert.True(await espService.Eliminar(esp.EspecificacionId));
        Assert.False(await espService.Eliminar(esp.EspecificacionId));

        Assert.True(await prodService.Eliminar(prod.ProductoId));
        Assert.False(await prodService.Eliminar(prod.ProductoId));
    }
}
