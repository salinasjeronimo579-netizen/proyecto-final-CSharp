namespace CEntidades;

public class CECategorias
{
    private int idCategoria;
    private string nombre = string.Empty;
    private string descripcion = string.Empty;
    private bool activo;

    public int IdCategoria { get => idCategoria; set => idCategoria = value; }
    public string Nombre { get => nombre; set => nombre = value; }
    public string Descripcion { get => descripcion; set => descripcion = value; }
    public bool Activo { get => activo; set => activo = value; }
}
