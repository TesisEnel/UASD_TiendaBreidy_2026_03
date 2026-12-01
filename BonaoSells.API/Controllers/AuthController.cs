using BonaoSells.Application.DTOs;
using BonaoSells.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BonaoSells.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UsuarioService _usuarioService;

    public AuthController(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto? request)
    {
        if (request == null ||
            string.IsNullOrWhiteSpace(request.UsuarioOCorreo) ||
            string.IsNullOrWhiteSpace(request.Contrasena))
        {
            return BadRequest(new LoginResultDto
            {
                Exito = false,
                MensajeError = "Debe ingresar el usuario o correo electrónico y la contraseña."
            });
        }

        var resultado = await _usuarioService.Autenticar(request.UsuarioOCorreo, request.Contrasena);

        if (!resultado.Exito)
        {
            if (resultado.MensajeError?.Contains("inactivo", StringComparison.OrdinalIgnoreCase) == true)
                return StatusCode(StatusCodes.Status403Forbidden, resultado);

            return Unauthorized(resultado);
        }

        return Ok(resultado);
    }
}
