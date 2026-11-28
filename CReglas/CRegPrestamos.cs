using System.ComponentModel.DataAnnotations;
using System.Data;
using CDatos;
using CEntidades;

namespace CReglas;

public class CRegPrestamos
{
    private readonly CDPrestamos odatprestamos;

    public CRegPrestamos(string cadenaConexion)
    {
        Cconexion oconexion = new Cconexion(cadenaConexion);
        odatprestamos = new CDPrestamos(oconexion);
    }

    public bool Guardar_prestamo(CEPrestamos oentprestamo, int diasPrestamo = 7)
    {
        if (oentprestamo is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentprestamo.IdLector <= 0)
            throw new ValidationException("El identificador IdLector debe ser mayor a cero.");
        if (oentprestamo.IdLibro <= 0)
            throw new ValidationException("El identificador IdLibro debe ser mayor a cero.");
        if (oentprestamo.IdUsuarioPrestamo <= 0)
            throw new ValidationException("El identificador IdUsuarioPrestamo debe ser mayor a cero.");
        if (diasPrestamo <= 0 || diasPrestamo > 365)
            throw new ValidationException("Los días de préstamo deben estar entre 1 y 365.");
        if (oentprestamo.Observaciones?.Length > 500)
            throw new ValidationException("El campo Observaciones no puede superar 500 caracteres.");

        return odatprestamos.Guardar_prestamo(oentprestamo, diasPrestamo);
    }

    public bool Devolver_prestamo(CEPrestamos oentprestamo)
    {
        if (oentprestamo is null)
            throw new ValidationException("Debe proporcionar los datos de la entidad.");
        if (oentprestamo.IdPrestamo <= 0)
            throw new ValidationException("El identificador IdPrestamo debe ser mayor a cero.");
        if (oentprestamo.IdUsuarioDevolucion <= 0)
            throw new ValidationException("El identificador IdUsuarioDevolucion debe ser mayor a cero.");
        if (oentprestamo.Observaciones?.Length > 500)
            throw new ValidationException("El campo Observaciones no puede superar 500 caracteres.");

        return odatprestamos.Devolver_prestamo(oentprestamo);
    }
    public DataSet Listar_prestamos(bool incluirDevueltos = false)
    {
        return odatprestamos.Listar_prestamos(incluirDevueltos);
    }
}
