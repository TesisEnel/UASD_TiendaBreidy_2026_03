using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using BonaoSells.API.Controllers;
using BonaoSells.Application.DTOs;
using BonaoSells.Application.Services;
using BonaoSells.Blazor.Services;
using BonaoSells.Infrastructure.Data;
using BonaoSells.Infrastructure.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BonaoSells.ApplicationTest;

public class AutenticacionTests
{
    private static BonaoSellsContext CrearContextoEnMemoria()
    {
        var options = new DbContextOptionsBuilder<BonaoSellsContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new BonaoSellsContext(options);
    }

    private static async Task<(UsuarioDto Activo, UsuarioDto Inactivo)> SeedUsuariosAsync(BonaoSellsContext context, UsuarioService service)
    {
        var empleadoActivo = new Empleado
        {
            Nombre = "Juan",
            Apellido = "Pérez",
            Cargo = "Vendedor",
            Email = "juan.perez@bonaosells.com"
        };
        var empleadoInactivo = new Empleado
        {
            Nombre = "Ana",
            Apellido = "Gómez",
            Cargo = "Cajera",
            Email = "ana.gomez@bonaosells.com"
        };

        context.Empleados.AddRange(empleadoActivo, empleadoInactivo);
        await context.SaveChangesAsync();

        var activo = await service.Crear(new UsuarioDto
        {
            EmpleadoId = empleadoActivo.EmpleadoId,
            NombreUsuario = "jperez",
            Activo = true
        }, "ClaveSegura123!");

        var inactivo = await service.Crear(new UsuarioDto
        {
            EmpleadoId = empleadoInactivo.EmpleadoId,
            NombreUsuario = "agomez",
            Activo = false
        }, "ClaveInactiva123!");

        return (activo, inactivo);
    }

    [Fact]
    public async Task CrearUsuario_AlmacenaContrasenaHasheada_NuncaTextoPlano()
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        var (activo, _) = await SeedUsuariosAsync(context, service);

        var usuarioBd = await context.Usuarios.FindAsync(activo.UsuarioId);

        Assert.NotNull(usuarioBd);
        Assert.NotEqual("ClaveSegura123!", usuarioBd!.ContrasenaHash);
        Assert.False(string.IsNullOrWhiteSpace(usuarioBd.ContrasenaHash));
    }

    [Fact]
    public async Task Autenticar_CredencialesValidasPorUsuario_RetornaExito()
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        await SeedUsuariosAsync(context, service);

        var resultado = await service.Autenticar("jperez", "ClaveSegura123!");

        Assert.True(resultado.Exito);
        Assert.Null(resultado.MensajeError);
        Assert.NotNull(resultado.Usuario);
        Assert.Equal("jperez", resultado.Usuario!.NombreUsuario);
        Assert.Equal("Juan Pérez", resultado.NombreCompleto);
        Assert.Equal("juan.perez@bonaosells.com", resultado.Email);
        Assert.Equal("Vendedor", resultado.Cargo);
    }

    [Fact]
    public async Task Autenticar_CredencialesValidasPorCorreo_RetornaExito()
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        await SeedUsuariosAsync(context, service);

        var resultado = await service.Autenticar("  JUAN.PEREZ@BONAOSELLS.COM ", "ClaveSegura123!");

        Assert.True(resultado.Exito);
        Assert.NotNull(resultado.Usuario);
        Assert.Equal("jperez", resultado.Usuario!.NombreUsuario);
    }

    [Fact]
    public async Task Autenticar_ContrasenaIncorrecta_RetornaError()
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        await SeedUsuariosAsync(context, service);

        var resultado = await service.Autenticar("jperez", "ContrasenaEquivocada");

        Assert.False(resultado.Exito);
        Assert.Null(resultado.Usuario);
        Assert.False(string.IsNullOrWhiteSpace(resultado.MensajeError));
    }

    [Fact]
    public async Task Autenticar_UsuarioInexistente_RetornaError()
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        await SeedUsuariosAsync(context, service);

        var resultado = await service.Autenticar("noexiste", "ClaveSegura123!");

        Assert.False(resultado.Exito);
        Assert.Null(resultado.Usuario);
        Assert.False(string.IsNullOrWhiteSpace(resultado.MensajeError));
    }

    [Theory]
    [InlineData("", "ClaveSegura123!")]
    [InlineData("   ", "ClaveSegura123!")]
    [InlineData("jperez", "")]
    [InlineData("jperez", "   ")]
    public async Task Autenticar_CamposVacios_SolicitaDatos(string usuario, string contrasena)
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        await SeedUsuariosAsync(context, service);

        var resultado = await service.Autenticar(usuario, contrasena);

        Assert.False(resultado.Exito);
        Assert.Contains("Debe ingresar", resultado.MensajeError);
    }

    [Fact]
    public async Task Autenticar_UsuarioInactivo_ImpideAcceso()
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        await SeedUsuariosAsync(context, service);

        var resultado = await service.Autenticar("agomez", "ClaveInactiva123!");

        Assert.False(resultado.Exito);
        Assert.Null(resultado.Usuario);
        Assert.Contains("inactivo", resultado.MensajeError, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AuthController_Login_CredencialesCorrectas_RetornaOk()
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        await SeedUsuariosAsync(context, service);
        var controller = new AuthController(service);

        var actionResult = await controller.Login(new LoginRequestDto
        {
            UsuarioOCorreo = "jperez",
            Contrasena = "ClaveSegura123!"
        });

        var ok = Assert.IsType<OkObjectResult>(actionResult);
        var dto = Assert.IsType<LoginResultDto>(ok.Value);
        Assert.True(dto.Exito);
        Assert.NotNull(dto.Usuario);
    }

    [Fact]
    public async Task AuthController_Login_ContrasenaIncorrecta_RetornaUnauthorized()
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        await SeedUsuariosAsync(context, service);
        var controller = new AuthController(service);

        var actionResult = await controller.Login(new LoginRequestDto
        {
            UsuarioOCorreo = "jperez",
            Contrasena = "Incorrecta"
        });

        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(actionResult);
        var dto = Assert.IsType<LoginResultDto>(unauthorized.Value);
        Assert.False(dto.Exito);
    }

    [Fact]
    public async Task AuthController_Login_CamposVacios_RetornaBadRequest()
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        var controller = new AuthController(service);

        var actionResult = await controller.Login(new LoginRequestDto
        {
            UsuarioOCorreo = "",
            Contrasena = ""
        });

        var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult);
        var dto = Assert.IsType<LoginResultDto>(badRequest.Value);
        Assert.False(dto.Exito);
    }

    [Fact]
    public async Task AuthController_Login_UsuarioInactivo_RetornaForbidden()
    {
        await using var context = CrearContextoEnMemoria();
        var service = new UsuarioService(context);
        await SeedUsuariosAsync(context, service);
        var controller = new AuthController(service);

        var actionResult = await controller.Login(new LoginRequestDto
        {
            UsuarioOCorreo = "agomez",
            Contrasena = "ClaveInactiva123!"
        });

        var forbidden = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(StatusCodes.Status403Forbidden, forbidden.StatusCode);
        var dto = Assert.IsType<LoginResultDto>(forbidden.Value);
        Assert.False(dto.Exito);
    }

    [Fact]
    public async Task AuthApiService_CamposVacios_RetornaErrorSinLlamarApi()
    {
        var handler = new FakeHttpMessageHandler(_ =>
            throw new InvalidOperationException("No debía invocar HTTP con campos vacíos."));
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5011") };
        var apiService = new AuthApiService(httpClient);

        var resultado = await apiService.LoginAsync("", "");

        Assert.False(resultado.Exito);
        Assert.Contains("Debe ingresar", resultado.MensajeError);
    }

    [Fact]
    public async Task AuthApiService_RespuestaExitosa_DeserializaUsuario()
    {
        var payload = JsonSerializer.Serialize(new LoginResponse
        {
            Exito = true,
            NombreCompleto = "Juan Pérez",
            Usuario = new UsuarioAuthDto { UsuarioId = 1, EmpleadoId = 2, NombreUsuario = "jperez", Activo = true }
        });

        var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        });

        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5011") };
        var apiService = new AuthApiService(httpClient);

        var resultado = await apiService.LoginAsync("jperez", "ClaveSegura123!");

        Assert.True(resultado.Exito);
        Assert.NotNull(resultado.Usuario);
        Assert.Equal("jperez", resultado.Usuario!.NombreUsuario);
    }

    private sealed class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_responder(request));
        }
    }
}
