using System.Data;
using CEntidades;

namespace CReglas;

public class CRegLogin
{
    private readonly CRegUsuarios reglas;
    private readonly Dictionary<string, IntentosLogin> intentos = new Dictionary<string, IntentosLogin>();
    private readonly object control = new object();

    private class IntentosLogin
    {
        public int Fallos;
        public DateTime Vencimiento;
    }

    public CRegLogin(string cadenaConexion)
    {
        reglas = new CRegUsuarios(cadenaConexion);
    }

    public DataSet Consultar_login(CEUsuarios usuario, string contrasena)
    {
        // Compartido por todos los navegadores; no permite saltarse el límite con peticiones simultáneas.
        lock (control)
        {
            DateTime ahora = DateTime.UtcNow;
            foreach (string nombre in intentos.Keys.ToList())
            {
                if (intentos[nombre].Vencimiento <= ahora)
                    intentos.Remove(nombre);
            }

            string clave = usuario.NombreUsuario.Trim().ToUpperInvariant();
            if (!intentos.ContainsKey(clave))
                intentos[clave] = new IntentosLogin { Vencimiento = ahora.AddMinutes(5) };

            IntentosLogin registro = intentos[clave];
            if (registro.Fallos >= 3)
                throw new UnauthorizedAccessException("Alcanzaste los 3 intentos fallidos. Espera 5 minutos desde el último intento permitido para volver a iniciar sesión.");

            try
            {
                DataSet resultado = reglas.Consultar_para_login_usuario(usuario, contrasena);
                intentos.Remove(clave);
                return resultado;
            }
            catch (UnauthorizedAccessException)
            {
                registro.Fallos++;
                if (registro.Fallos == 3)
                {
                    registro.Vencimiento = DateTime.UtcNow.AddMinutes(5);
                    throw new UnauthorizedAccessException("Alcanzaste los 3 intentos fallidos. Tu acceso está bloqueado durante 5 minutos.");
                }

                int restantes = 3 - registro.Fallos;
                throw new UnauthorizedAccessException($"Usuario o contraseña incorrectos. Intentos restantes: {restantes}.");
            }
        }
    }
}
