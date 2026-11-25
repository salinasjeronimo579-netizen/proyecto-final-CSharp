using Microsoft.Data.SqlClient;

namespace CDatos;

public class Cconexion
{
    private readonly string cadena;

    public Cconexion(string cadenaConexion)
    {
        cadena = cadenaConexion;
    }

    public SqlConnection Conectar()
    {
        SqlConnection oconectar = new SqlConnection(cadena);
        try
        {
            oconectar.Open();
            return oconectar;
        }
        catch
        {
            oconectar.Dispose();
            throw;
        }
    }
}
