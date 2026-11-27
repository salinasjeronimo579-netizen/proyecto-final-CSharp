using System.ComponentModel.DataAnnotations;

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
    [Required(ErrorMessage = "El campo Documento es obligatorio.")]
    [StringLength(20, ErrorMessage = "El campo Documento no puede superar 20 caracteres.")]
    public string Documento { get => documento; set => documento = value; }

    [Required(ErrorMessage = "El campo Nombres es obligatorio.")]
    [StringLength(100, ErrorMessage = "El campo Nombres no puede superar 100 caracteres.")]
    public string Nombres { get => nombres; set => nombres = value; }

    [Required(ErrorMessage = "El campo Apellidos es obligatorio.")]
    [StringLength(100, ErrorMessage = "El campo Apellidos no puede superar 100 caracteres.")]
    public string Apellidos { get => apellidos; set => apellidos = value; }

    [Required(ErrorMessage = "El campo Correo es obligatorio.")]
    [StringLength(254, ErrorMessage = "El campo Correo no puede superar 254 caracteres.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
    public string Correo { get => correo; set => correo = value; }

    [StringLength(25, ErrorMessage = "El campo Teléfono no puede superar 25 caracteres.")]
    public string Telefono { get => telefono; set => telefono = value; }
    public string Estado { get => estado; set => estado = value; }
    public DateTime FechaRegistro { get => fechaRegistro; set => fechaRegistro = value; }
}
