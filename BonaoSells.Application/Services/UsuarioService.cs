using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BonaoSells.Application.DTOs;
using BonaoSells.Infrastructure.Data;
using BonaoSells.Infrastructure.Models;

namespace BonaoSells.Application.Services;

public class UsuarioService
{
    private readonly BonaoSellsContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public UsuarioService(BonaoSellsContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    public async Task<List<UsuarioDto>> ObtenerTodos()
    {
        return await _context.Usuarios
            .Select(u => new UsuarioDto
            {
                UsuarioId = u.UsuarioId,
                EmpleadoId = u.EmpleadoId,
                NombreUsuario = u.NombreUsuario,
                Activo = u.Activo
            })
            .ToListAsync();
    }

    public async Task<UsuarioDto?> ObtenerPorId(int id)
    {
        return await _context.Usuarios
            .Where(u => u.UsuarioId == id)
            .Select(u => new UsuarioDto
            {
                UsuarioId = u.UsuarioId,
                EmpleadoId = u.EmpleadoId,
                NombreUsuario = u.NombreUsuario,
                Activo = u.Activo
            })
            .FirstOrDefaultAsync();
    }

    public async Task<UsuarioDto> Crear(UsuarioDto dto, string contrasena)
    {
        var usuario = new Usuario
        {
            EmpleadoId = dto.EmpleadoId,
            NombreUsuario = dto.NombreUsuario,
            Activo = dto.Activo
        };

        usuario.ContrasenaHash = _passwordHasher.HashPassword(usuario, contrasena);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        dto.UsuarioId = usuario.UsuarioId;

        return dto;
    }

    public async Task<bool> Actualizar(int id, UsuarioDto dto)
    {
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return false;

        usuario.EmpleadoId = dto.EmpleadoId;
        usuario.NombreUsuario = dto.NombreUsuario;
        usuario.Activo = dto.Activo;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CambiarContrasena(int id, string nuevaContrasena)
    {
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return false;

        usuario.ContrasenaHash = _passwordHasher.HashPassword(usuario, nuevaContrasena);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Eliminar(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return false;

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<LoginResultDto> Autenticar(string usuarioOCorreo, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(usuarioOCorreo) || string.IsNullOrWhiteSpace(contrasena))
        {
            return new LoginResultDto
            {
                Exito = false,
                MensajeError = "Debe ingresar el usuario o correo electrónico y la contraseña."
            };
        }

        var identificador = usuarioOCorreo.Trim().ToLower();

        var usuario = await _context.Usuarios
            .Include(u => u.Empleado)
            .FirstOrDefaultAsync(u =>
                u.NombreUsuario.ToLower() == identificador ||
                (u.Empleado != null && u.Empleado.Email != null && u.Empleado.Email.ToLower() == identificador));

        if (usuario == null || string.IsNullOrWhiteSpace(usuario.ContrasenaHash))
        {
            return new LoginResultDto
            {
                Exito = false,
                MensajeError = "Usuario o contraseña incorrectos."
            };
        }

        PasswordVerificationResult resultadoVerificacion;
        try
        {
            resultadoVerificacion = _passwordHasher.VerifyHashedPassword(usuario, usuario.ContrasenaHash, contrasena);
        }
        catch (FormatException)
        {
            resultadoVerificacion = PasswordVerificationResult.Failed;
        }

        if (resultadoVerificacion == PasswordVerificationResult.Failed)
        {
            return new LoginResultDto
            {
                Exito = false,
                MensajeError = "Usuario o contraseña incorrectos."
            };
        }

        if (!usuario.Activo)
        {
            return new LoginResultDto
            {
                Exito = false,
                MensajeError = "El usuario está inactivo. Contacte al administrador."
            };
        }

        if (resultadoVerificacion == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.ContrasenaHash = _passwordHasher.HashPassword(usuario, contrasena);
            await _context.SaveChangesAsync();
        }

        var nombreCompleto = string.Join(" ",
            new[] { usuario.Empleado?.Nombre, usuario.Empleado?.Apellido }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

        return new LoginResultDto
        {
            Exito = true,
            Usuario = new UsuarioDto
            {
                UsuarioId = usuario.UsuarioId,
                EmpleadoId = usuario.EmpleadoId,
                NombreUsuario = usuario.NombreUsuario,
                Activo = usuario.Activo
            },
            NombreCompleto = string.IsNullOrWhiteSpace(nombreCompleto) ? usuario.NombreUsuario : nombreCompleto,
            Email = usuario.Empleado?.Email,
            Cargo = usuario.Empleado?.Cargo
        };
    }
}
