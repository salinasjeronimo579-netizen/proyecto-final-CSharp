using System.Data;
using CDatos;
using CEntidades;
using System.ComponentModel.DataAnnotations;
namespace CReglas;

public class CRegUsuarios
{
    private readonly CDUsuarios odatusuarios;

    public CRegUsuarios(string cadenaConexion)
    {
        Cconexion oconexion = new Cconexion(cadenaConexion);
        odatusuarios = new CDUsuarios(oconexion);
    }

    public bool Guardar_usuario(CEUsuarios oentusuario, string contrasena)
    {
        if (oentusuario is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (string.IsNullOrWhiteSpace(oentusuario.NombreUsuario))
            throw new ValidationException("El campo NombreUsuario es obligatorio.");
        if (oentusuario.NombreUsuario.Length > 50)
            throw new ValidationException("El campo NombreUsuario no puede superar 50 caracteres.");
        if (string.IsNullOrWhiteSpace(oentusuario.NombreCompleto))
            throw new ValidationException("El campo Nombres es obligatorio.");
        if (oentusuario.NombreCompleto.Length > 150)
            throw new ValidationException("El campo Nombres no puede superar 150 caracteres.");
        if (string.IsNullOrWhiteSpace(oentusuario.Rol))
            throw new ValidationException("El campo Rol es obligatorio.");
        if (oentusuario.Rol.Length > 20)
            throw new ValidationException("El campo Rol no puede superar 20 caracteres.");
        if (oentusuario.Rol != "Administrador" && oentusuario.Rol != "Bibliotecario")
            throw new ValidationException("El rol debe ser Administrador o Bibliotecario.");

        if (string.IsNullOrEmpty(contrasena))
        {
            throw new ValidationException("La contraseña es obligatoria.");
        }
        if (contrasena.Length < 8)
            throw new ValidationException("La contraseña debe tener al menos 8 caracteres.");

        oentusuario.ClaveHash = BCrypt.Net.BCrypt.HashPassword(contrasena);

        return odatusuarios.Guardar_usuario(oentusuario);
    }

    public DataSet Consultar_para_login_usuario(CEUsuarios oentusuario, string contrasena)
    {
        if (oentusuario is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (string.IsNullOrWhiteSpace(oentusuario.NombreUsuario))
            throw new ValidationException("El campo NombreUsuario es obligatorio.");
        if (oentusuario.NombreUsuario.Length > 50)
            throw new ValidationException("El campo NombreUsuario no puede superar 50 caracteres.");

        if (string.IsNullOrEmpty(contrasena))
        {
            throw new ValidationException("La contraseña es obligatoria");
        }

        DataSet resultadoConsulta = odatusuarios.Consultar_para_login_usuario(oentusuario);

        if (resultadoConsulta.Tables.Count == 0 || resultadoConsulta.Tables[0].Rows.Count == 0)
        {
            throw new UnauthorizedAccessException(
                "Usuario o contraseña incorrectos.");
        }

        DataRow fila = resultadoConsulta.Tables[0].Rows[0];

        string contrasenaGuardada = fila["ClaveHash"].ToString()!;
        bool activo = Convert.ToBoolean(fila["Activo"]);

        if (!activo || !BCrypt.Net.BCrypt.Verify(contrasena, contrasenaGuardada))
        {
            throw new UnauthorizedAccessException(
             "Usuario o contraseña incorrectos.");
        }

        return resultadoConsulta;

    }

    public DataSet Listar_usuarios(bool incluirInactivos = false)
    {
        return odatusuarios.Listar_usuarios(incluirInactivos);
    }

    public bool Actualizar_usuario(CEUsuarios oentusuario)
    {
        if (oentusuario is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentusuario.IdUsuario <= 0)
            throw new ValidationException("El identificador IdUsuario debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(oentusuario.NombreCompleto))
            throw new ValidationException("El campo NombreCompleto es obligatorio.");
        if (oentusuario.NombreCompleto.Length > 150)
            throw new ValidationException("El campo NombreCompleto no puede superar 150 caracteres.");
        if (string.IsNullOrWhiteSpace(oentusuario.Rol))
            throw new ValidationException("El campo Rol es obligatorio.");
        if (oentusuario.Rol.Length > 20)
            throw new ValidationException("El campo Rol no puede superar 20 caracteres.");
        if (oentusuario.Rol != "Administrador" && oentusuario.Rol != "Bibliotecario")
            throw new ValidationException("El rol debe ser Administrador o Bibliotecario.");

        return odatusuarios.Actualizar_usuario(oentusuario);
    }

    public bool Cambiar_contrasena_usuario(CEUsuarios usuario, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 8)
            throw new ValidationException("La contraseña debe tener al menos 8 caracteres.");

        usuario.ClaveHash = BCrypt.Net.BCrypt.HashPassword(contrasena);
        return Cambiar_clave_usuario(usuario);
    }

    public bool Cambiar_clave_usuario(CEUsuarios oentusuario)
    {
        if (oentusuario is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentusuario.IdUsuario <= 0)
            throw new ValidationException("El identificador IdUsuario debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(oentusuario.ClaveHash))
            throw new ValidationException("El campo ClaveHash es obligatorio.");
        if (oentusuario.ClaveHash.Length > 255)
            throw new ValidationException("El campo ClaveHash no puede superar 255 caracteres.");

        return odatusuarios.Cambiar_clave_usuario(oentusuario);
    }

    public bool Cambiar_estado_usuario(CEUsuarios oentusuario)
    {
        if (oentusuario is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentusuario.IdUsuario <= 0)
            throw new ValidationException("El identificador IdUsuario debe ser mayor a cero.");

        return odatusuarios.Cambiar_estado_usuario(oentusuario);
    }
    public static string Version_clave(string hash)
    {
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(hash);
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
    }

    public bool Validar_sesion(string nombre, string id, string rol, string version)
    {
        using DataSet ds = odatusuarios.Consultar_para_login_usuario(new CEUsuarios { NombreUsuario = nombre });
        if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            return false;

        DataRow fila = ds.Tables[0].Rows[0];
        return Convert.ToBoolean(fila["Activo"])
            && fila["IdUsuario"].ToString() == id
            && fila["Rol"].ToString() == rol
            && Version_clave(fila["ClaveHash"].ToString()!) == version;
    }
}
