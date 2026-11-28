using System.Security.Claims;
using CReglas;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;

namespace Presentacion.Seguridad;

// Revisa las sesiones abiertas cuando Admin cambia un rol, estado o contraseña.
public class SesionUsuarios : RevalidatingServerAuthenticationStateProvider
{
    private readonly IServiceScopeFactory servicios;

    public SesionUsuarios(ILoggerFactory logger, IServiceScopeFactory servicios) : base(logger)
    {
        this.servicios = servicios;
    }

    protected override TimeSpan RevalidationInterval => TimeSpan.FromSeconds(30);

    protected override Task<bool> ValidateAuthenticationStateAsync(AuthenticationState estado, CancellationToken cancellationToken)
    {
        using var scope = servicios.CreateScope();
        var reglas = scope.ServiceProvider.GetRequiredService<CRegUsuarios>();
        return Task.FromResult(Validar_usuario(estado.User, reglas));
    }

    public static bool Validar_usuario(ClaimsPrincipal usuario, CRegUsuarios reglas)
    {
        if (usuario.Identity?.IsAuthenticated != true)
            return false;
        try
        {
            return reglas.Validar_sesion(
                usuario.Identity.Name ?? "",
                usuario.FindFirstValue(ClaimTypes.NameIdentifier) ?? "",
                usuario.FindFirstValue(ClaimTypes.Role) ?? "",
                usuario.FindFirstValue("VersionClave") ?? "");
        }
        catch
        {
            return false;
        }
    }
}
