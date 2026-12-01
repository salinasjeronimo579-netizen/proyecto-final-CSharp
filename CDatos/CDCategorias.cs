using System.Data;
using Microsoft.Data.SqlClient;
using CEntidades;

namespace CDatos;

public class CDCategorias
{
    private readonly Cconexion oconexion;

    public CDCategorias(Cconexion conexion)
    {
        oconexion = conexion;
    }

    public bool Guardar_categoria(CECategorias ocategoria)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Categorias_Insertar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = ocategoria.Nombre;
        ocmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 300).Value = (object?)ocategoria.Descripcion ?? DBNull.Value;
        ocmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Direction = ParameterDirection.Output;

        ocmd.ExecuteNonQuery();
        ocategoria.IdCategoria = Convert.ToInt32(ocmd.Parameters["@IdCategoria"].Value);
        return true;
    }

    public bool Actualizar_categoria(CECategorias ocategoria)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Categorias_Actualizar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = ocategoria.IdCategoria;
        ocmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = ocategoria.Nombre;
        ocmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 300).Value = (object?)ocategoria.Descripcion ?? DBNull.Value;

        ocmd.ExecuteNonQuery();
        return true;
    }

    public bool Cambiar_estado_categoria(CECategorias ocategoria)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Categorias_CambiarEstado", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = ocategoria.IdCategoria;
        ocmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = ocategoria.Activo;

        ocmd.ExecuteNonQuery();
        return true;
    }

    public DataSet Listar_categorias(bool incluirInactivos = false)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Categorias_Listar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IncluirInactivas", SqlDbType.Bit).Value = incluirInactivos;

        using SqlDataAdapter oadapter = new SqlDataAdapter(ocmd);
        DataSet ods = new DataSet();
        oadapter.Fill(ods);
        return ods;
    }
}
