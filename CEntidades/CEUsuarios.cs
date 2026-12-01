namespace CEntidades;

public class CEUsuarios
{
    private int idUsuario;
    private string nombreUsuario = string.Empty;
    private string claveHash = string.Empty;
    private string nombreCompleto = string.Empty;
    private string rol = string.Empty;
    private bool activo;
    private DateTime fechaRegistro;

    public int IdUsuario { get => idUsuario; set => idUsuario = value; }
    public string NombreUsuario { get => nombreUsuario; set => nombreUsuario = value; }
    public string ClaveHash { get => claveHash; set => claveHash = value; }
    public string NombreCompleto { get => nombreCompleto; set => nombreCompleto = value; }
    public string Rol { get => rol; set => rol = value; }
    public bool Activo { get => activo; set => activo = value; }
    public DateTime FechaRegistro { get => fechaRegistro; set => fechaRegistro = value; }
}
