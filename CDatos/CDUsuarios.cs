using System.Data;
using Microsoft.Data.SqlClient;
using CEntidades;

namespace CDatos;

public class CDUsuarios
{
    private readonly Cconexion oconexion;

    public CDUsuarios(Cconexion conexion)
    {
        oconexion = conexion;
    }

    public bool Guardar_usuario(CEUsuarios ousuario)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Usuarios_Insertar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 50).Value = ousuario.NombreUsuario;
        ocmd.Parameters.Add("@ClaveHash", SqlDbType.VarChar, 255).Value = ousuario.ClaveHash;
        ocmd.Parameters.Add("@NombreCompleto", SqlDbType.NVarChar, 150).Value = ousuario.NombreCompleto;
        ocmd.Parameters.Add("@Rol", SqlDbType.VarChar, 20).Value = ousuario.Rol;
        ocmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Direction = ParameterDirection.Output;

        ocmd.ExecuteNonQuery();
        ousuario.IdUsuario = Convert.ToInt32(ocmd.Parameters["@IdUsuario"].Value);
        return true;
    }

    public DataSet Consultar_para_login_usuario(CEUsuarios ousuario)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Usuarios_ObtenerParaLogin", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 50).Value = ousuario.NombreUsuario;

        using SqlDataAdapter oadapter = new SqlDataAdapter(ocmd);
        DataSet ods = new DataSet();
        oadapter.Fill(ods);
        return ods;
    }

    public DataSet Listar_usuarios(bool incluirInactivos = false)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Usuarios_Listar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IncluirInactivos", SqlDbType.Bit).Value = incluirInactivos;

        using SqlDataAdapter oadapter = new SqlDataAdapter(ocmd);
        DataSet ods = new DataSet();
        oadapter.Fill(ods);
        return ods;
    }

    public bool Actualizar_usuario(CEUsuarios ousuario)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Usuarios_Actualizar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = ousuario.IdUsuario;
        ocmd.Parameters.Add("@NombreCompleto", SqlDbType.NVarChar, 150).Value = ousuario.NombreCompleto;
        ocmd.Parameters.Add("@Rol", SqlDbType.VarChar, 20).Value = ousuario.Rol;

        ocmd.ExecuteNonQuery();
        return true;
    }

    public bool Cambiar_clave_usuario(CEUsuarios ousuario)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Usuarios_CambiarClave", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = ousuario.IdUsuario;
        ocmd.Parameters.Add("@ClaveHash", SqlDbType.VarChar, 255).Value = ousuario.ClaveHash;

        ocmd.ExecuteNonQuery();
        return true;
    }

    public bool Cambiar_estado_usuario(CEUsuarios ousuario)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Usuarios_CambiarEstado", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = ousuario.IdUsuario;
        ocmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = ousuario.Activo;

        ocmd.ExecuteNonQuery();
        return true;
    }
}
