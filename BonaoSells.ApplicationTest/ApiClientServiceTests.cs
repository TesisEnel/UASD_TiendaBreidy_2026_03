using System.Net;
using System.Text;
using System.Text.Json;
using BonaoSells.Blazor.Models;
using BonaoSells.Blazor.Services;

namespace BonaoSells.ApplicationTest;

public class ApiClientServiceTests
{
    [Fact]
    public async Task GetListAsync_RetornaListaDeserializada()
    {
        var json = JsonSerializer.Serialize(new List<CategoriaModel>
        {
            new() { CategoriaId = 1, Nombre = "Electrónica", Descripcion = "Equipos" }
        });

        var client = CrearCliente(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });

        var res = await client.GetListAsync<CategoriaModel>("api/categorias");

        Assert.True(res.Exito);
        Assert.NotNull(res.Data);
        Assert.Single(res.Data!);
        Assert.Equal("Electrónica", res.Data![0].Nombre);
    }

    [Fact]
    public async Task PostAsync_RetornaErrorClaro_CuandoApiRespondeBadRequest()
    {
        var client = CrearCliente(_ => new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent("La contraseña es obligatoria.", Encoding.UTF8, "text/plain")
        });

        var res = await client.PostAsync<MetodoPagoModel, MetodoPagoModel>("api/metodopagos", new MetodoPagoModel { Nombre = "" });

        Assert.False(res.Exito);
        Assert.Equal("La contraseña es obligatoria.", res.MensajeError);
    }

    [Fact]
    public async Task PutPatchDelete_RetornanExito_CuandoApiRespondeNoContent()
    {
        var client = CrearCliente(_ => new HttpResponseMessage(HttpStatusCode.NoContent));

        var putRes = await client.PutAsync("api/metodopagos/1", new MetodoPagoModel { MetodoPagoId = 1, Nombre = "Efectivo" });
        var patchRes = await client.PatchAsync("api/usuarios/1/contrasena", new CambiarContrasenaModel { NuevaContrasena = "123" });
        var delRes = await client.DeleteAsync("api/metodopagos/1");

        Assert.True(putRes.Exito);
        Assert.True(patchRes.Exito);
        Assert.True(delRes.Exito);
    }

    [Fact]
    public async Task GetListAsync_ErrorDeRed_RetornaMensajeAmigable()
    {
        var client = CrearCliente(_ => throw new HttpRequestException("Connection refused"));

        var res = await client.GetListAsync<ProductoModel>("api/productos");

        Assert.False(res.Exito);
        Assert.Contains("BonaoSells.API", res.MensajeError);
    }

    private static ApiClientService CrearCliente(Func<HttpRequestMessage, HttpResponseMessage> handlerFunc)
    {
        var http = new HttpClient(new StubHandler(handlerFunc))
        {
            BaseAddress = new Uri("http://localhost:5011")
        };
        return new ApiClientService(http);
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}
