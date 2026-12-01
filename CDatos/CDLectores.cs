using System.Data;
using Microsoft.Data.SqlClient;
using CEntidades;

namespace CDatos;

public class CDLectores
{
    private readonly Cconexion oconexion;

    public CDLectores(Cconexion conexion)
    {
        oconexion = conexion;
    }

    public bool Guardar_lector(CELectores olector)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Lectores_Insertar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@Documento", SqlDbType.VarChar, 20).Value = olector.Documento;
        ocmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 100).Value = olector.Nombres;
        ocmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 100).Value = olector.Apellidos;
        ocmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 254).Value = olector.Correo;
        ocmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 25).Value = (object?)olector.Telefono ?? DBNull.Value;
        ocmd.Parameters.Add("@IdLector", SqlDbType.Int).Direction = ParameterDirection.Output;

        ocmd.ExecuteNonQuery();
        olector.IdLector = Convert.ToInt32(ocmd.Parameters["@IdLector"].Value);
        return true;
    }

    public bool Actualizar_lector(CELectores olector)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Lectores_Actualizar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdLector", SqlDbType.Int).Value = olector.IdLector;
        ocmd.Parameters.Add("@Documento", SqlDbType.VarChar, 20).Value = olector.Documento;
        ocmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 100).Value = olector.Nombres;
        ocmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 100).Value = olector.Apellidos;
        ocmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 254).Value = olector.Correo;
        ocmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 25).Value = (object?)olector.Telefono ?? DBNull.Value;

        ocmd.ExecuteNonQuery();
        return true;
    }

    public bool Cambiar_estado_lector(CELectores olector)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Lectores_CambiarEstado", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdLector", SqlDbType.Int).Value = olector.IdLector;
        ocmd.Parameters.Add("@Estado", SqlDbType.VarChar, 15).Value = olector.Estado;

        ocmd.ExecuteNonQuery();
        return true;
    }

    public DataSet Consultar_lector(CELectores olector)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Lectores_ObtenerPorDocumento", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@Documento", SqlDbType.VarChar, 20).Value = olector.Documento;

        using SqlDataAdapter oadapter = new SqlDataAdapter(ocmd);
        DataSet ods = new DataSet();
        oadapter.Fill(ods);
        return ods;
    }

    public DataSet Buscar_lectores(string? texto = null)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Lectores_Buscar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@Texto", SqlDbType.NVarChar, 100).Value = (object?)texto ?? DBNull.Value;

        using SqlDataAdapter oadapter = new SqlDataAdapter(ocmd);
        DataSet ods = new DataSet();
        oadapter.Fill(ods);
        return ods;
    }
}
