namespace CEntidades;

public class CEPrestamos
{
    private int idPrestamo;
    private int idLector;
    private int idLibro;
    private int idUsuarioPrestamo;
    private int idUsuarioDevolucion;
    private DateTime fechaPrestamo;
    private DateTime fechaDevolucion;
    private string observaciones = string.Empty;

    public int IdPrestamo { get => idPrestamo; set => idPrestamo = value; }
    public int IdLector { get => idLector; set => idLector = value; }
    public int IdLibro { get => idLibro; set => idLibro = value; }
    public int IdUsuarioPrestamo { get => idUsuarioPrestamo; set => idUsuarioPrestamo = value; }
    public int IdUsuarioDevolucion { get => idUsuarioDevolucion; set => idUsuarioDevolucion = value; }
    public DateTime FechaPrestamo { get => fechaPrestamo; set => fechaPrestamo = value; }
    public DateTime FechaDevolucion { get => fechaDevolucion; set => fechaDevolucion = value; }
    public string Observaciones { get => observaciones; set => observaciones = value; }
}
