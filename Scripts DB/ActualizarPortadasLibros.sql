-- Actualiza bases existentes para registrar, consultar y editar portadas.
-- Conserva los libros actuales; puede ejecutarse nuevamente.
-- Ejecutar con sqlcmd -b para detenerse ante cualquier error.
USE Biblioteca;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.Libros', 'url_portada') IS NULL
    ALTER TABLE dbo.Libros ADD url_portada NVARCHAR(500) NULL;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Libros_Insertar
    @IdCategoria INT,
    @ISBN        VARCHAR(13),
    @Titulo      NVARCHAR(200),
    @Autor       NVARCHAR(200),
    @StockTotal  INT,
    @url_portada NVARCHAR(500) = NULL,
    @IdLibro     INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF @StockTotal < 0
        THROW 50030, 'El stock no puede ser negativo.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE IdCategoria = @IdCategoria AND Activo = 1)
        THROW 50031, 'La categoría no existe o está inactiva.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Libros WHERE ISBN = @ISBN)
        THROW 50032, 'Ya existe un libro con ese ISBN.', 1;

    INSERT INTO dbo.Libros (IdCategoria, ISBN, Titulo, Autor, StockTotal, StockDisponible, url_portada)
    VALUES (@IdCategoria, @ISBN, @Titulo, @Autor, @StockTotal, @StockTotal, @url_portada);

    SET @IdLibro = SCOPE_IDENTITY();
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Libros_Actualizar
    @IdLibro     INT,
    @IdCategoria INT,
    @ISBN        VARCHAR(13),
    @Titulo      NVARCHAR(200),
    @Autor       NVARCHAR(200),
    @StockTotal  INT,
    @url_portada NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @StockTotalActual INT, @StockDisponibleActual INT, @Prestados INT;

        SELECT @StockTotalActual = StockTotal, @StockDisponibleActual = StockDisponible
        FROM dbo.Libros WITH (UPDLOCK, ROWLOCK)
        WHERE IdLibro = @IdLibro;

        IF @StockTotalActual IS NULL
            THROW 50033, 'El libro no existe.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE IdCategoria = @IdCategoria AND Activo = 1)
            THROW 50031, 'La categoría no existe o está inactiva.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Libros WHERE ISBN = @ISBN AND IdLibro <> @IdLibro)
            THROW 50032, 'Ya existe un libro con ese ISBN.', 1;

        SET @Prestados = @StockTotalActual - @StockDisponibleActual;

        IF @StockTotal < @Prestados
            THROW 50034, 'El stock total no puede ser menor a los ejemplares actualmente prestados.', 1;

        UPDATE dbo.Libros
        SET IdCategoria = @IdCategoria, ISBN = @ISBN, Titulo = @Titulo, Autor = @Autor,
            StockTotal = @StockTotal,
            StockDisponible = @StockTotal - @Prestados,
            url_portada = ISNULL(@url_portada, url_portada)
        WHERE IdLibro = @IdLibro;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Libros_Buscar
    @Texto            NVARCHAR(200) = NULL,
    @IncluirInactivos BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT l.IdLibro, l.ISBN, l.Titulo, l.Autor, l.url_portada,
           l.IdCategoria, c.Nombre AS Categoria,
           l.StockTotal, l.StockDisponible, l.Activo
    FROM dbo.Libros l
    INNER JOIN dbo.Categorias c ON c.IdCategoria = l.IdCategoria
    WHERE (@IncluirInactivos = 1 OR l.Activo = 1)
      AND (@Texto IS NULL
           OR l.ISBN   LIKE '%' + @Texto + '%'
           OR l.Titulo LIKE '%' + @Texto + '%'
           OR l.Autor  LIKE '%' + @Texto + '%')
    ORDER BY l.Titulo;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Libros_ObtenerPorId
    @IdLibro INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdLibro, IdCategoria, ISBN, Titulo, Autor, url_portada, StockTotal, StockDisponible, Activo
    FROM dbo.Libros
    WHERE IdLibro = @IdLibro;
END;
GO
COMMIT TRANSACTION;
GO
