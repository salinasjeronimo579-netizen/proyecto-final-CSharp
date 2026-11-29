using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Data.SqlClient;

try
{
    // Localiza el proyecto aunque dotnet run se ejecute desde otra carpeta.
    DirectoryInfo? raiz = new DirectoryInfo(AppContext.BaseDirectory);
    while (raiz != null && !File.Exists(Path.Combine(raiz.FullName, "Presentacion", "appsettings.json")))
        raiz = raiz.Parent;
    if (raiz == null)
        throw new Exception("No se encontró la configuración del proyecto Biblioteca.");

    string cadena = string.Empty;
    foreach (string nombre in new[] { "appsettings.json", "appsettings.Local.json" })
    {
        string ruta = Path.Combine(raiz.FullName, "Presentacion", nombre);
        if (!File.Exists(ruta)) continue;
        using JsonDocument archivo = JsonDocument.Parse(File.ReadAllText(ruta));
        if (archivo.RootElement.TryGetProperty("ConnectionStrings", out JsonElement conexiones)
            && conexiones.TryGetProperty("nombreBD", out JsonElement valor))
            cadena = valor.GetString() ?? string.Empty;
    }
    cadena = Environment.GetEnvironmentVariable("ConnectionStrings__nombreBD") ?? cadena;
    var configuracion = new SqlConnectionStringBuilder(cadena);
    if (!string.Equals(configuracion.InitialCatalog, "Biblioteca", StringComparison.OrdinalIgnoreCase))
        throw new Exception("El seeder solo puede ejecutarse sobre la base Biblioteca.");

    string[] usuarios = { "seed_admin_ana", "seed_admin_luis", "seed_biblio_maria", "seed_biblio_carlos", "seed_biblio_sofia" };
    var claves = new Dictionary<string, string>();
    using SqlConnection conexion = new SqlConnection(cadena);
    conexion.Open();
    using SqlCommand comando = new SqlCommand(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "PoblarBiblioteca.sql")), conexion);
    comando.CommandTimeout = 120;
    for (int i = 0; i < usuarios.Length; i++)
    {
        string clave = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18));
        claves.Add(usuarios[i], clave);
        string hash = BCrypt.Net.BCrypt.HashPassword(clave);
        if (!BCrypt.Net.BCrypt.Verify(clave, hash))
            throw new Exception("No se pudo verificar el hash bcrypt.");
        comando.Parameters.Add("@Hash" + (i + 1), SqlDbType.VarChar, 255).Value = hash;
    }

    var credenciales = new List<string>();
    using SqlDataReader resultado = comando.ExecuteReader();
    while (resultado.Read())
    {
        string usuario = resultado.GetString(0);
        credenciales.Add(usuario + " | " + resultado.GetString(1) + " | " + claves[usuario]);
    }
    if (resultado.NextResult())
    {
        while (resultado.Read())
            Console.WriteLine(resultado.GetString(0) + ": " + resultado.GetInt32(1));
    }

    if (credenciales.Count > 0)
    {
        string ruta = Path.Combine(raiz.FullName, "seeder", "credenciales.local.txt");
        if (!OperatingSystem.IsWindows())
        {
            // Crea el archivo con acceso exclusivo para el propietario desde el principio.
            using var archivo = new FileStream(ruta, new FileStreamOptions
            {
                Mode = FileMode.Append, Access = FileAccess.Write,
                UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite
            });
            File.SetUnixFileMode(ruta, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            using var escritor = new StreamWriter(archivo);
            foreach (string linea in credenciales) escritor.WriteLine(linea);
        }
        else
            File.AppendAllLines(ruta, credenciales);
        Console.WriteLine("Credenciales de las cuentas nuevas: seeder/credenciales.local.txt (ignorado por Git).");
    }
    else
        Console.WriteLine("No se crearon cuentas nuevas; las contraseñas existentes no cambiaron.");

}
catch (Exception ex)
{
    Console.Error.WriteLine("No se pudo completar el seeder: " + ex.Message);
    Environment.ExitCode = 1;
}
