using System.ComponentModel.DataAnnotations;
using System.Data;
using CDatos;
using CEntidades;

namespace CReglas;

public class CRegCategorias
{
    private readonly CDCategorias odatcategorias;

    public CRegCategorias(string cadenaConexion)
    {
        Cconexion oconexion = new Cconexion(cadenaConexion);
        odatcategorias = new CDCategorias(oconexion);
    }

    public bool Guardar_categoria(CECategorias oentcategoria)
    {
        if (oentcategoria is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (string.IsNullOrWhiteSpace(oentcategoria.Nombre))
            throw new ValidationException("El campo Nombre es obligatorio.");
        if (oentcategoria.Nombre.Length > 100)
            throw new ValidationException("El campo Nombre no puede superar 100 caracteres.");
        if (oentcategoria.Descripcion?.Length > 300)
            throw new ValidationException("El campo Descripcion no puede superar 300 caracteres.");

        return odatcategorias.Guardar_categoria(oentcategoria);
    }

    public bool Actualizar_categoria(CECategorias oentcategoria)
    {
        if (oentcategoria is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentcategoria.IdCategoria <= 0)
            throw new ValidationException("El identificador IdCategoria debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(oentcategoria.Nombre))
            throw new ValidationException("El campo Nombre es obligatorio.");
        if (oentcategoria.Nombre.Length > 100)
            throw new ValidationException("El campo Nombre no puede superar 100 caracteres.");
        if (oentcategoria.Descripcion?.Length > 300)
            throw new ValidationException("El campo Descripcion no puede superar 300 caracteres.");

        return odatcategorias.Actualizar_categoria(oentcategoria);
    }

    public bool Cambiar_estado_categoria(CECategorias oentcategoria)
    {
        if (oentcategoria is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentcategoria.IdCategoria <= 0)
            throw new ValidationException("El identificador IdCategoria debe ser mayor a cero.");

        return odatcategorias.Cambiar_estado_categoria(oentcategoria);
    }

    public DataSet Listar_categorias(bool incluirInactivos = false)
    {
        return odatcategorias.Listar_categorias(incluirInactivos);
    }
}
