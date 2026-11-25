using Presentacion.Components;
using CReglas;
using Microsoft.AspNetCore.Authentication.Cookies;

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

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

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

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
.AddCookie(options =>
{
    options.LoginPath = "/login"; //si el usuario no esta autenticado lo redirige a esta ruta
    options.ExpireTimeSpan = TimeSpan.FromHours(2); //tiempo que durara la sesión
});

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();


