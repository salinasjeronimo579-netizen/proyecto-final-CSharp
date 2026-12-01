namespace CEntidades;

public class CELectores
{
    private int idLector;
    private string documento = string.Empty;
    private string nombres = string.Empty;
    private string apellidos = string.Empty;
    private string correo = string.Empty;
    private string telefono = string.Empty;
    private string estado = string.Empty;
    private DateTime fechaRegistro;

    public int IdLector { get => idLector; set => idLector = value; }
    public string Documento { get => documento; set => documento = value; }

    public string Nombres { get => nombres; set => nombres = value; }

    public string Apellidos { get => apellidos; set => apellidos = value; }

    public string Correo { get => correo; set => correo = value; }

    public string Telefono { get => telefono; set => telefono = value; }
    public string Estado { get => estado; set => estado = value; }
    public DateTime FechaRegistro { get => fechaRegistro; set => fechaRegistro = value; }
}
