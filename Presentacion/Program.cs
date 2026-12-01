using Presentacion.Components;
using Presentacion.Seguridad;
using Microsoft.AspNetCore.Components.Authorization;
using CReglas;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using CEntidades;
using System.Data;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Antiforgery;

var builder = WebApplication.CreateBuilder(args);

// La conexion local se conserva fuera del control de versiones.
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
    builder.Configuration.AddEnvironmentVariables();
}

builder.Services.AddScoped(sp => new CRegLibros(
    sp.GetRequiredService<IConfiguration>().GetConnectionString("nombreBD")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'nombreBD' en ConnectionStrings.")));

builder.Services.AddScoped(sp => new CRegUsuarios(
    sp.GetRequiredService<IConfiguration>().GetConnectionString("nombreBD")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'nombreBD' en ConnectionStrings.")));

builder.Services.AddScoped(sp => new CRegLectores(
    sp.GetRequiredService<IConfiguration>().GetConnectionString("nombreBD")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'nombreBD' en ConnectionStrings.")));

builder.Services.AddScoped(sp => new CRegCategorias(
    sp.GetRequiredService<IConfiguration>().GetConnectionString("nombreBD")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'nombreBD' en ConnectionStrings.")));

builder.Services.AddScoped(sp => new CRegPrestamos(
    sp.GetRequiredService<IConfiguration>().GetConnectionString("nombreBD")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'nombreBD'.")));

// Una instancia conserva los intentos mientras la aplicación está encendida.
builder.Services.AddSingleton(sp => new CRegLogin(
    sp.GetRequiredService<IConfiguration>().GetConnectionString("nombreBD")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'nombreBD'.")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login"; //si el usuario no esta autenticado lo redirige a esta ruta
        options.ExpireTimeSpan = TimeSpan.FromHours(2); //tiempo que durara la sesión
        options.Events.OnValidatePrincipal = async contexto =>
        {
            var reglas = contexto.HttpContext.RequestServices.GetRequiredService<CRegUsuarios>();
            if (!SesionUsuarios.Validar_usuario(contexto.Principal!, reglas))
            {
                contexto.RejectPrincipal();
                await contexto.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<AuthenticationStateProvider, SesionUsuarios>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// VALIDACIÓN DEL LOGIN
app.MapPost("/auth/login", async (
    HttpContext httpContext,
    [FromForm] string usuario,
    [FromForm] string password,
    CRegLogin reglas,
    ILogger<Program> logger) =>
{
    if (string.IsNullOrWhiteSpace(usuario) || usuario.Length > 50 || string.IsNullOrWhiteSpace(password))
    {
        return Results.Redirect("/login?error=" + Uri.EscapeDataString("Escribe un usuario válido y su contraseña."));
    }

    var datosLogin = new CEUsuarios { NombreUsuario = usuario.Trim() };
    DataSet user;
    try
    {
        user = reglas.Consultar_login(datosLogin, password);
    }
    catch (UnauthorizedAccessException ex)
    {
        return Results.Redirect("/login?error=" + Uri.EscapeDataString(ex.Message));
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "No se pudo iniciar sesión.");
        return Results.Redirect("/login?error=" + Uri.EscapeDataString("No se pudo iniciar sesión. Inténtalo nuevamente más tarde."));
    }

    using (user)
    {
        var fila = user.Tables[0].Rows[0];
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, fila["IdUsuario"].ToString() ?? ""),
            new Claim(ClaimTypes.Name, fila["NombreUsuario"].ToString() ?? ""),
            new Claim(ClaimTypes.Role, fila["Rol"].ToString() ?? ""),
            new Claim("VersionClave", CRegUsuarios.Version_clave(fila["ClaveHash"].ToString()!))
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }

    return Results.Redirect("/");
});

app.MapPost("/auth/logout", async (HttpContext httpContext, IAntiforgery antiforgery) =>
{
    try
    {
        await antiforgery.ValidateRequestAsync(httpContext);
    }
    catch (AntiforgeryValidationException)
    {
        return Results.BadRequest("No se pudo cerrar sesión. Recarga la página e inténtalo nuevamente.");
    }

    await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/login?cerrada=true");
}).RequireAuthorization();

// VALIDACIÓN PARA REGISTRAR USUARIOS
app.MapPost("/usuarios/registro", (
    [FromForm] string rol,
    [FromForm] string nombre,
    [FromForm] string usuario,
    [FromForm] string password,
    CRegUsuarios reglas) =>
{
    var nuevoUsuario = new CEUsuarios
    {
        NombreCompleto = nombre,
        NombreUsuario = usuario,
        Rol = rol,
        Activo = true
    };

    try
    {
        bool guardar = reglas.Guardar_usuario(nuevoUsuario, password);

        if (!guardar)
        {
            return Results.Redirect("/usuarios/registro?error=No%20se%20pudo%20registrar%20el%20usuario");
        }

        return Results.Redirect("/usuarios/registro?creado=true");
    }
    catch (ValidationException ex)
    {
        string mensaje = Uri.EscapeDataString(ex.Message);

        return Results.Redirect(
            $"/usuarios/registro?error={mensaje}");
    }

}).RequireAuthorization(policy =>
    policy.RequireRole("Administrador"));

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
