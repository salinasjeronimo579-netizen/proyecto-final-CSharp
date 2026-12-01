USE [Biblioteca];
GO
CREATE OR ALTER PROCEDURE dbo.sp_Prestamos_Listar
    @IncluirDevueltos BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IdPrestamo, p.IdLector, p.IdLibro, l.Documento,
           l.Nombres + N' ' + l.Apellidos AS Lector, b.Titulo AS Libro,
           p.FechaPrestamo, p.FechaVencimiento, p.FechaDevolucion, p.Observaciones,
           CASE WHEN p.FechaDevolucion IS NOT NULL THEN N'Devuelto'
                WHEN p.FechaVencimiento < SYSDATETIME() THEN N'Vencido'
                ELSE N'Pendiente' END AS Estado
    FROM dbo.Prestamos p
    INNER JOIN dbo.Lectores l ON l.IdLector = p.IdLector
    INNER JOIN dbo.Libros b ON b.IdLibro = p.IdLibro
    WHERE @IncluirDevueltos = 1 OR p.FechaDevolucion IS NULL
    ORDER BY p.FechaPrestamo DESC, p.IdPrestamo DESC;
END;
GO
