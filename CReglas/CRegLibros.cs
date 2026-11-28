using System.Data;
using System.ComponentModel.DataAnnotations;
using CDatos;
using CEntidades;

namespace CReglas;

public class CRegLibros
{
    private readonly CDLibros odatlibros;

    public CRegLibros(string cadenaConexion)
    {
        Cconexion oconexion = new Cconexion(cadenaConexion);
        odatlibros = new CDLibros(oconexion);
    }

    public bool Guardar_libro(CELibros oentlibro)
    {
        if (oentlibro is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");

        oentlibro.ISBN1 = oentlibro.ISBN1?.Trim() ?? string.Empty;
        oentlibro.Titulo = oentlibro.Titulo?.Trim() ?? string.Empty;
        oentlibro.Autor = oentlibro.Autor?.Trim() ?? string.Empty;
        if (oentlibro.IdCategoria <= 0)
            throw new ValidationException("El identificador IdCategoria debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(oentlibro.ISBN1))
            throw new ValidationException("El campo ISBN es obligatorio.");
        if (oentlibro.ISBN1.Length > 13)
            throw new ValidationException("El campo ISBN no puede superar 13 caracteres.");
        if (string.IsNullOrWhiteSpace(oentlibro.Titulo))
            throw new ValidationException("El campo Titulo es obligatorio.");
        if (oentlibro.Titulo.Length > 200)
            throw new ValidationException("El campo Titulo no puede superar 200 caracteres.");
        if (string.IsNullOrWhiteSpace(oentlibro.Autor))
            throw new ValidationException("El campo Autor es obligatorio.");
        if (oentlibro.Autor.Length > 200)
            throw new ValidationException("El campo Autor no puede superar 200 caracteres.");
        if (oentlibro.StockTotal < 0)
            throw new ValidationException("El stock total no puede ser negativo.");

        return odatlibros.Guardar_libro(oentlibro);
    }

    public bool Actualizar_libro(CELibros oentlibro)
    {
        if (oentlibro is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentlibro.IdLibro <= 0)
            throw new ValidationException("El identificador IdLibro debe ser mayor a cero.");
        if (oentlibro.IdCategoria <= 0)
            throw new ValidationException("El identificador IdCategoria debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(oentlibro.ISBN1))
            throw new ValidationException("El campo ISBN es obligatorio.");
        if (oentlibro.ISBN1.Length > 13)
            throw new ValidationException("El campo ISBN no puede superar 13 caracteres.");
        if (string.IsNullOrWhiteSpace(oentlibro.Titulo))
            throw new ValidationException("El campo Titulo es obligatorio.");
        if (oentlibro.Titulo.Length > 200)
            throw new ValidationException("El campo Titulo no puede superar 200 caracteres.");
        if (string.IsNullOrWhiteSpace(oentlibro.Autor))
            throw new ValidationException("El campo Autor es obligatorio.");
        if (oentlibro.Autor.Length > 200)
            throw new ValidationException("El campo Autor no puede superar 200 caracteres.");
        if (oentlibro.StockTotal < 0)
            throw new ValidationException("El stock total no puede ser negativo.");

        return odatlibros.Actualizar_libro(oentlibro);
    }

    public bool Cambiar_estado_libro(CELibros oentlibro)
    {
        if (oentlibro is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentlibro.IdLibro <= 0)
            throw new ValidationException("El identificador IdLibro debe ser mayor a cero.");

        return odatlibros.Cambiar_estado_libro(oentlibro);
    }

    public DataSet Buscar_libros(string? texto = null, bool incluirInactivos = false)
    {
        if (texto?.Length > 200)
            throw new Exception("El campo Texto no puede superar 200 caracteres.");

        return odatlibros.Buscar_libros(texto, incluirInactivos);
    }

    public DataSet Consultar_libro(CELibros oentlibro)
    {
        if (oentlibro is null)
            throw new Exception("Debe proporcionar los datos de la entidad.");
        if (oentlibro.IdLibro <= 0)
            throw new Exception("El identificador IdLibro debe ser mayor a cero.");

        return odatlibros.Consultar_libro(oentlibro);
    }
}
