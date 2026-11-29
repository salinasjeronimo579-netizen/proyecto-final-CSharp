-- Completa únicamente portadas vacías con imágenes de prueba.
USE Biblioteca;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
UPDATE dbo.Libros
SET url_portada = CONCAT('https://picsum.photos/seed/booker-libro-', IdLibro, '/300/450')
WHERE NULLIF(LTRIM(RTRIM(url_portada)), '') IS NULL;
SELECT @@ROWCOUNT AS PortadasAgregadas;
COMMIT TRANSACTION;
SELECT COUNT(*) AS LibrosSinPortada
FROM dbo.Libros
WHERE NULLIF(LTRIM(RTRIM(url_portada)), '') IS NULL;
GO
