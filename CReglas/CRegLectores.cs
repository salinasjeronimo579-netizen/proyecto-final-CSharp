using System.Data;
using System.ComponentModel.DataAnnotations;
using CDatos;
using CEntidades;

namespace CReglas;

public class CRegLectores
{
    private readonly CDLectores odatlectores;

    public CRegLectores(string cadenaConexion)
    {
        Cconexion oconexion = new Cconexion(cadenaConexion);
        odatlectores = new CDLectores(oconexion);
    }

    public bool Guardar_lector(CELectores oentlector)
    {
        if (oentlector is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");

        oentlector.Documento = oentlector.Documento?.Trim() ?? string.Empty;
        oentlector.Nombres = oentlector.Nombres?.Trim() ?? string.Empty;
        oentlector.Apellidos = oentlector.Apellidos?.Trim() ?? string.Empty;
        oentlector.Correo = oentlector.Correo?.Trim() ?? string.Empty;
        oentlector.Telefono = oentlector.Telefono?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(oentlector.Documento))
            throw new ValidationException("El campo Documento es obligatorio.");
        if (oentlector.Documento.Length > 20)
            throw new ValidationException("El campo Documento no puede superar 20 caracteres.");
        if (string.IsNullOrWhiteSpace(oentlector.Nombres))
            throw new ValidationException("El campo Nombres es obligatorio.");
        if (oentlector.Nombres.Length > 100)
            throw new ValidationException("El campo Nombres no puede superar 100 caracteres.");
        if (string.IsNullOrWhiteSpace(oentlector.Apellidos))
            throw new ValidationException("El campo Apellidos es obligatorio.");
        if (oentlector.Apellidos.Length > 100)
            throw new ValidationException("El campo Apellidos no puede superar 100 caracteres.");
        if (string.IsNullOrWhiteSpace(oentlector.Correo))
            throw new ValidationException("El campo Correo es obligatorio.");
        if (oentlector.Correo.Length > 254)
            throw new ValidationException("El campo Correo no puede superar 254 caracteres.");
        if (!new EmailAddressAttribute().IsValid(oentlector.Correo))
            throw new ValidationException("Ingresa un correo electrónico válido.");
        if (oentlector.Telefono.Length > 25)
            throw new ValidationException("El campo Teléfono no puede superar 25 caracteres.");

        return odatlectores.Guardar_lector(oentlector);
    }

    public bool Actualizar_lector(CELectores oentlector)
    {
        if (oentlector is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentlector.IdLector <= 0)
            throw new ValidationException("El identificador IdLector debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(oentlector.Documento))
            throw new ValidationException("El campo Documento es obligatorio.");
        if (oentlector.Documento.Length > 20)
            throw new ValidationException("El campo Documento no puede superar 20 caracteres.");
        if (string.IsNullOrWhiteSpace(oentlector.Nombres))
            throw new ValidationException("El campo Nombres es obligatorio.");
        if (oentlector.Nombres.Length > 100)
            throw new ValidationException("El campo Nombres no puede superar 100 caracteres.");
        if (string.IsNullOrWhiteSpace(oentlector.Apellidos))
            throw new ValidationException("El campo Apellidos es obligatorio.");
        if (oentlector.Apellidos.Length > 100)
            throw new ValidationException("El campo Apellidos no puede superar 100 caracteres.");
        if (string.IsNullOrWhiteSpace(oentlector.Correo))
            throw new ValidationException("El campo Correo es obligatorio.");
        if (oentlector.Correo.Length > 254)
            throw new ValidationException("El campo Correo no puede superar 254 caracteres.");
        if (!new EmailAddressAttribute().IsValid(oentlector.Correo))
            throw new ValidationException("Ingresa un correo electrónico válido.");
        if (oentlector.Telefono?.Length > 25)
            throw new ValidationException("El campo Telefono no puede superar 25 caracteres.");

        return odatlectores.Actualizar_lector(oentlector);
    }

    public bool Cambiar_estado_lector(CELectores oentlector)
    {
        if (oentlector is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentlector.IdLector <= 0)
            throw new ValidationException("El identificador IdLector debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(oentlector.Estado))
            throw new ValidationException("El campo Estado es obligatorio.");
        if (oentlector.Estado.Length > 15)
            throw new ValidationException("El campo Estado no puede superar 15 caracteres.");
        if (oentlector.Estado != "Activo" && oentlector.Estado != "Suspendido" && oentlector.Estado != "Inactivo")
            throw new ValidationException("El estado debe ser Activo, Suspendido o Inactivo.");

        return odatlectores.Cambiar_estado_lector(oentlector);
    }

    public DataSet Consultar_lector(CELectores oentlector)
    {
        if (oentlector is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (string.IsNullOrWhiteSpace(oentlector.Documento))
            throw new ValidationException("El campo Documento es obligatorio.");
        if (oentlector.Documento.Length > 20)
            throw new ValidationException("El campo Documento no puede superar 20 caracteres.");

        return odatlectores.Consultar_lector(oentlector);
    }

    public DataSet Buscar_lectores(string? texto = null)
    {
        if (texto?.Length > 100)
            throw new ValidationException("El campo Texto no puede superar 100 caracteres.");

        return odatlectores.Buscar_lectores(texto);
    }
}
