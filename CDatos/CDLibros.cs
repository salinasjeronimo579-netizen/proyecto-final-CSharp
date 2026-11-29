using System.Data;
using Microsoft.Data.SqlClient;
using CEntidades;

namespace CDatos;

public class CDLibros
{
    private readonly Cconexion oconexion;

    public CDLibros(Cconexion conexion)
    {
        oconexion = conexion;
    }

    public bool Guardar_libro(CELibros olibro)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Libros_Insertar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = olibro.IdCategoria;
        ocmd.Parameters.Add("@ISBN", SqlDbType.VarChar, 13).Value = olibro.ISBN1;
        ocmd.Parameters.Add("@Titulo", SqlDbType.NVarChar, 200).Value =olibro.Titulo;
        ocmd.Parameters.Add("@Autor", SqlDbType.NVarChar, 200).Value =olibro.Autor;
        ocmd.Parameters.Add("@StockTotal", SqlDbType.Int).Value =olibro.StockTotal;
        ocmd.Parameters.Add("@IdLibro", SqlDbType.Int).Direction = ParameterDirection.Output;
        ocmd.Parameters.Add("@url_portada", SqlDbType.NVarChar, 500).Value = (object?)olibro.UrlPortada ?? DBNull.Value;

        ocmd.ExecuteNonQuery();
        olibro.IdLibro = Convert.ToInt32(ocmd.Parameters["@IdLibro"].Value);
        return true;
    }

    public bool Actualizar_libro(CELibros oligro)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Libros_Actualizar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdLibro", SqlDbType.Int).Value = oligro.IdLibro;
        ocmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = oligro.IdCategoria;
        ocmd.Parameters.Add("@ISBN", SqlDbType.VarChar, 13).Value = oligro.ISBN1;
        ocmd.Parameters.Add("@Titulo", SqlDbType.NVarChar, 200).Value = oligro.Titulo;
        ocmd.Parameters.Add("@Autor", SqlDbType.NVarChar, 200).Value = oligro.Autor;
        ocmd.Parameters.Add("@StockTotal", SqlDbType.Int).Value = oligro.StockTotal;
        ocmd.Parameters.Add("@url_portada", SqlDbType.NVarChar, 500).Value = (object?)oligro.UrlPortada ?? DBNull.Value;

        ocmd.ExecuteNonQuery();
        return true;
    }

    public bool Cambiar_estado_libro(CELibros oligro)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Libros_CambiarEstado", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdLibro", SqlDbType.Int).Value = oligro.IdLibro;
        ocmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = oligro.Activo;

        ocmd.ExecuteNonQuery();
        return true;
    }

    public DataSet Buscar_libros(string? texto = null, bool incluirInactivos = false)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Libros_Buscar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@Texto", SqlDbType.NVarChar, 200).Value = (object?)texto ?? DBNull.Value;
        ocmd.Parameters.Add("@IncluirInactivos", SqlDbType.Bit).Value = incluirInactivos;

        using SqlDataAdapter oadapter = new SqlDataAdapter(ocmd);
        DataSet ods = new DataSet();
        oadapter.Fill(ods);
        return ods;
    }

    public DataSet Consultar_libro(CELibros oligro)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Libros_ObtenerPorId", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdLibro", SqlDbType.Int).Value = oligro.IdLibro;

        using SqlDataAdapter oadapter = new SqlDataAdapter(ocmd);
        DataSet ods = new DataSet();
        oadapter.Fill(ods);
        return ods;
    }
}
