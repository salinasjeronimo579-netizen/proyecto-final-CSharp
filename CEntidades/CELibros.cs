using System.ComponentModel.DataAnnotations;

namespace CEntidades;

public class CELibros
{
    private int idLibro;
    private int idCategoria;
    private string ISBN = string.Empty;
    private string titulo = string.Empty;
    private string autor = string.Empty;
    private int stockTotal;
    private int stockDisponible;
    private bool activo;

    public int IdLibro { get => idLibro; set => idLibro = value; }
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
    public int IdCategoria { get => idCategoria; set => idCategoria = value; }
    [Required(ErrorMessage = "El campo ISBN es obligatorio.")]
    [StringLength(13, ErrorMessage = "El campo ISBN no puede superar 13 caracteres.")]
    public string ISBN1 { get => ISBN; set => ISBN = value; }
    [Required(ErrorMessage = "El campo Título es obligatorio.")]
    [StringLength(200, ErrorMessage = "El campo Título no puede superar 200 caracteres.")]
    public string Titulo { get => titulo; set => titulo = value; }
    [Required(ErrorMessage = "El campo Autor es obligatorio.")]
    [StringLength(200, ErrorMessage = "El campo Autor no puede superar 200 caracteres.")]
    public string Autor { get => autor; set => autor = value; }
    [Range(0, int.MaxValue, ErrorMessage = "La cantidad de ejemplares no puede ser negativa.")]
    public int StockTotal { get => stockTotal; set => stockTotal = value; }
    public int StockDisponible { get => stockDisponible; set => stockDisponible = value; }
    public bool Activo { get => activo; set => activo = value; }
}