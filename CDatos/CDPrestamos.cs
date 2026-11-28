using System.Data;
using Microsoft.Data.SqlClient;
using CEntidades;

namespace CDatos;

public class CDPrestamos
{
    private readonly Cconexion oconexion;

    public CDPrestamos(Cconexion conexion)
    {
        oconexion = conexion;
    }

    public bool Guardar_prestamo(CEPrestamos oprestamo, int diasPrestamo = 7)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Prestamos_Registrar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdLector", SqlDbType.Int).Value = oprestamo.IdLector;
        ocmd.Parameters.Add("@IdLibro", SqlDbType.Int).Value = oprestamo.IdLibro;
        ocmd.Parameters.Add("@IdUsuarioPrestamo", SqlDbType.Int).Value = oprestamo.IdUsuarioPrestamo;
        ocmd.Parameters.Add("@DiasPrestamo", SqlDbType.Int).Value = diasPrestamo;
        ocmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value = (object?)oprestamo.Observaciones ?? DBNull.Value;
        ocmd.Parameters.Add("@IdPrestamo", SqlDbType.Int).Direction = ParameterDirection.Output;

        ocmd.ExecuteNonQuery();
        oprestamo.IdPrestamo = Convert.ToInt32(ocmd.Parameters["@IdPrestamo"].Value);
        return true;
    }

    public bool Devolver_prestamo(CEPrestamos oprestamo)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Prestamos_Devolver", cn);
        ocmd.CommandType = CommandType.StoredProcedure;

        ocmd.Parameters.Add("@IdPrestamo", SqlDbType.Int).Value = oprestamo.IdPrestamo;
        ocmd.Parameters.Add("@IdUsuarioDevolucion", SqlDbType.Int).Value = oprestamo.IdUsuarioDevolucion;
        ocmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(oprestamo.Observaciones) ? DBNull.Value : oprestamo.Observaciones;

        ocmd.ExecuteNonQuery();
        return true;
    }
    public DataSet Listar_prestamos(bool incluirDevueltos = false)
    {
        using SqlConnection cn = oconexion.Conectar();
        using SqlCommand ocmd = new SqlCommand("dbo.sp_Prestamos_Listar", cn);
        ocmd.CommandType = CommandType.StoredProcedure;
        ocmd.Parameters.Add("@IncluirDevueltos", SqlDbType.Bit).Value = incluirDevueltos;
        using SqlDataAdapter oadapter = new SqlDataAdapter(ocmd);
        DataSet ods = new DataSet();
        oadapter.Fill(ods);
        return ods;
    }
}
