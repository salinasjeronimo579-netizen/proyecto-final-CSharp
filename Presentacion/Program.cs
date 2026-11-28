using Presentacion.Components;
using CReglas;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using CEntidades;
using System.Data;
using System.ComponentModel.DataAnnotations;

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

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login"; //si el usuario no esta autenticado lo redirige a esta ruta
        options.ExpireTimeSpan = TimeSpan.FromHours(2); //tiempo que durara la sesión
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// VALIDACIÓN DEL LOGIN
app.MapPost("/auth/login", async (
    HttpContext httpContext,
    [FromForm] string usuario,
    [FromForm] string password,
    CRegUsuarios reglas) =>
{
    var datosLogin = new CEUsuarios
    {
        NombreUsuario = usuario
    };

    if (string.IsNullOrWhiteSpace(usuario) ||
        usuario.Length > 50 ||
        string.IsNullOrWhiteSpace(password))
    {
        return Results.Redirect("/login?error=true");
    }

    DataSet user;

    try
    {
        user = reglas.Consultar_para_login_usuario(datosLogin, password);
    }
    catch (UnauthorizedAccessException)
    {
        return Results.Redirect("/login?error=true");
    }

    if (user == null || user.Tables.Count == 0 || user.Tables[0].Rows.Count == 0)
    {
        return Results.Redirect("/login?error=true");
    }

    var fila = user.Tables[0].Rows[0];

    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, fila["IdUsuario"].ToString() ?? ""),
        new Claim(ClaimTypes.Name, fila["NombreUsuario"].ToString() ?? ""),
        new Claim(ClaimTypes.Role, fila["Rol"].ToString() ?? "")
    };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(identity);

    await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

    return Results.Redirect("/");
});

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
