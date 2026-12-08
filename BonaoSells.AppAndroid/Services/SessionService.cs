using BonaoSells.Application.DTOs;

namespace BonaoSells.AppAndroid.Services;

public class SessionService
{
    public LoginResultDto? UsuarioActual { get; private set; }

    public bool EstaAutenticado => UsuarioActual?.Exito == true && UsuarioActual.Usuario != null;

    public void IniciarSesion(LoginResultDto resultado)
    {
        UsuarioActual = resultado;
    }

    public void CerrarSesion()
    {
        UsuarioActual = null;
    }
}
