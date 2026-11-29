
USE [Biblioteca];
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Categorias_Insertar
    @Nombre      NVARCHAR(100),
    @Descripcion NVARCHAR(300) = NULL,
    @IdCategoria INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = @Nombre)
        THROW 50001, 'Ya existe una categoría con ese nombre.', 1;

    INSERT INTO dbo.Categorias (Nombre, Descripcion)
    VALUES (@Nombre, @Descripcion);

    SET @IdCategoria = SCOPE_IDENTITY();
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Categorias_Actualizar
    @IdCategoria INT,
    @Nombre      NVARCHAR(100),
    @Descripcion NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE IdCategoria = @IdCategoria)
        THROW 50002, 'La categoría no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = @Nombre AND IdCategoria <> @IdCategoria)
        THROW 50001, 'Ya existe una categoría con ese nombre.', 1;

    UPDATE dbo.Categorias
    SET Nombre = @Nombre, Descripcion = @Descripcion
    WHERE IdCategoria = @IdCategoria;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Categorias_CambiarEstado
    @IdCategoria INT,
    @Activo      BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE IdCategoria = @IdCategoria)
        THROW 50002, 'La categoría no existe.', 1;

    UPDATE dbo.Categorias SET Activo = @Activo WHERE IdCategoria = @IdCategoria;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Categorias_Listar
    @IncluirInactivas BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdCategoria, Nombre, Descripcion, Activo
    FROM dbo.Categorias
    WHERE @IncluirInactivas = 1 OR Activo = 1
    ORDER BY Nombre;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_Insertar
    @NombreUsuario  NVARCHAR(50),
    @ClaveHash      VARCHAR(255),
    @NombreCompleto NVARCHAR(150),
    @Rol            VARCHAR(20),
    @IdUsuario      INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Rol NOT IN ('Administrador', 'Bibliotecario')
        THROW 50010, 'El rol debe ser Administrador o Bibliotecario.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE NombreUsuario = @NombreUsuario)
        THROW 50011, 'El nombre de usuario ya existe.', 1;

    INSERT INTO dbo.Usuarios (NombreUsuario, ClaveHash, NombreCompleto, Rol)
    VALUES (@NombreUsuario, @ClaveHash, @NombreCompleto, @Rol);

    SET @IdUsuario = SCOPE_IDENTITY();
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_ObtenerParaLogin
    @NombreUsuario NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, NombreUsuario, ClaveHash, NombreCompleto, Rol, Activo
    FROM dbo.Usuarios
    WHERE NombreUsuario = @NombreUsuario;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_Listar
    @IncluirInactivos BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, NombreUsuario, NombreCompleto, Rol, Activo, FechaRegistro
    FROM dbo.Usuarios
    WHERE @IncluirInactivos = 1 OR Activo = 1
    ORDER BY NombreCompleto;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_Actualizar
    @IdUsuario      INT,
    @NombreCompleto NVARCHAR(150),
    @Rol            VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario)
        THROW 50012, 'El usuario no existe.', 1;
    IF @Rol NOT IN ('Administrador', 'Bibliotecario')
        THROW 50010, 'El rol debe ser Administrador o Bibliotecario.', 1;

    UPDATE dbo.Usuarios
    SET NombreCompleto = @NombreCompleto, Rol = @Rol
    WHERE IdUsuario = @IdUsuario;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_CambiarClave
    @IdUsuario INT,
    @ClaveHash VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario)
        THROW 50012, 'El usuario no existe.', 1;

    UPDATE dbo.Usuarios SET ClaveHash = @ClaveHash WHERE IdUsuario = @IdUsuario;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuarios_CambiarEstado
    @IdUsuario INT,
    @Activo    BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario)
        THROW 50012, 'El usuario no existe.', 1;

    UPDATE dbo.Usuarios SET Activo = @Activo WHERE IdUsuario = @IdUsuario;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Lectores_Insertar
    @Documento VARCHAR(20),
    @Nombres   NVARCHAR(100),
    @Apellidos NVARCHAR(100),
    @Correo    NVARCHAR(254),
    @Telefono  VARCHAR(25) = NULL,
    @IdLector  INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Lectores WHERE Documento = @Documento)
        THROW 50020, 'Ya existe un lector con ese documento.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Lectores WHERE Correo = @Correo)
        THROW 50021, 'Ya existe un lector con ese correo.', 1;

    INSERT INTO dbo.Lectores (Documento, Nombres, Apellidos, Correo, Telefono)
    VALUES (@Documento, @Nombres, @Apellidos, @Correo, @Telefono);

    SET @IdLector = SCOPE_IDENTITY();
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Lectores_Actualizar
    @IdLector  INT,
    @Documento VARCHAR(20),
    @Nombres   NVARCHAR(100),
    @Apellidos NVARCHAR(100),
    @Correo    NVARCHAR(254),
    @Telefono  VARCHAR(25) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Lectores WHERE IdLector = @IdLector)
        THROW 50022, 'El lector no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Lectores WHERE Documento = @Documento AND IdLector <> @IdLector)
        THROW 50020, 'Ya existe un lector con ese documento.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Lectores WHERE Correo = @Correo AND IdLector <> @IdLector)
        THROW 50021, 'Ya existe un lector con ese correo.', 1;

    UPDATE dbo.Lectores
    SET Documento = @Documento, Nombres = @Nombres, Apellidos = @Apellidos,
        Correo = @Correo, Telefono = @Telefono
    WHERE IdLector = @IdLector;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Lectores_CambiarEstado
    @IdLector INT,
    @Estado   VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    IF @Estado NOT IN ('Activo', 'Suspendido', 'Inactivo')
        THROW 50023, 'El estado debe ser Activo, Suspendido o Inactivo.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Lectores WHERE IdLector = @IdLector)
        THROW 50022, 'El lector no existe.', 1;

    UPDATE dbo.Lectores SET Estado = @Estado WHERE IdLector = @IdLector;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Lectores_ObtenerPorDocumento
    @Documento VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdLector, Documento, Nombres, Apellidos, Correo, Telefono, Estado, FechaRegistro
    FROM dbo.Lectores
    WHERE Documento = @Documento;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Lectores_Buscar
    @Texto NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdLector, Documento, Nombres, Apellidos, Correo, Telefono, Estado, FechaRegistro
    FROM dbo.Lectores
    WHERE @Texto IS NULL
       OR Documento LIKE '%' + @Texto + '%'
       OR Nombres   LIKE '%' + @Texto + '%'
       OR Apellidos LIKE '%' + @Texto + '%'
       OR Correo    LIKE '%' + @Texto + '%'
    ORDER BY Apellidos, Nombres;
END;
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
CREATE OR ALTER PROCEDURE dbo.sp_Libros_CambiarEstado
    @IdLibro INT,
    @Activo  BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Libros WHERE IdLibro = @IdLibro)
        THROW 50033, 'El libro no existe.', 1;
    IF @Activo = 0 AND EXISTS (SELECT 1 FROM dbo.Prestamos WHERE IdLibro = @IdLibro AND FechaDevolucion IS NULL)
        THROW 50035, 'No se puede desactivar un libro con préstamos activos.', 1;

    UPDATE dbo.Libros SET Activo = @Activo WHERE IdLibro = @IdLibro;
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
CREATE OR ALTER PROCEDURE dbo.sp_Prestamos_Registrar
    @IdLector          INT,
    @IdLibro           INT,
    @IdUsuarioPrestamo INT,
    @DiasPrestamo      INT = 7,
    @Observaciones     NVARCHAR(500) = NULL,
    @IdPrestamo        INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @EstadoLector VARCHAR(15), @LibroActivo BIT, @StockDisponible INT;

        IF @DiasPrestamo <= 0
            THROW 50040, 'Los días de préstamo deben ser mayores a cero.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuarioPrestamo AND Activo = 1)
            THROW 50041, 'El usuario que registra el préstamo no existe o está inactivo.', 1;

        SELECT @EstadoLector = Estado
        FROM dbo.Lectores WITH (UPDLOCK, ROWLOCK)
        WHERE IdLector = @IdLector;

        IF @EstadoLector IS NULL
            THROW 50022, 'El lector no existe.', 1;
        IF @EstadoLector <> 'Activo'
            THROW 50042, 'El lector no está activo (suspendido o inactivo).', 1;

        SELECT @LibroActivo = Activo, @StockDisponible = StockDisponible
        FROM dbo.Libros WITH (UPDLOCK, ROWLOCK)
        WHERE IdLibro = @IdLibro;

        IF @LibroActivo IS NULL
            THROW 50033, 'El libro no existe.', 1;
        IF @LibroActivo = 0
            THROW 50043, 'El libro está inactivo.', 1;
        IF @StockDisponible <= 0
            THROW 50044, 'No hay ejemplares disponibles de este libro.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Prestamos
                   WHERE IdLector = @IdLector AND FechaDevolucion IS NULL
                     AND FechaVencimiento < SYSDATETIME())
            THROW 50045, 'El lector tiene préstamos vencidos sin devolver.', 1;

        IF (SELECT COUNT(*) FROM dbo.Prestamos
            WHERE IdLector = @IdLector AND FechaDevolucion IS NULL) >= 3
            THROW 50046, 'El lector ya tiene 3 préstamos activos.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Prestamos
                   WHERE IdLector = @IdLector AND IdLibro = @IdLibro AND FechaDevolucion IS NULL)
            THROW 50047, 'El lector ya tiene un ejemplar activo de este libro.', 1;

        INSERT INTO dbo.Prestamos
            (IdLector, IdLibro, IdUsuarioPrestamo, FechaPrestamo, FechaVencimiento, Observaciones)
        VALUES
            (@IdLector, @IdLibro, @IdUsuarioPrestamo, SYSDATETIME(),
             DATEADD(DAY, @DiasPrestamo, SYSDATETIME()), @Observaciones);

        SET @IdPrestamo = SCOPE_IDENTITY();

        UPDATE dbo.Libros
        SET StockDisponible = StockDisponible - 1
        WHERE IdLibro = @IdLibro;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Prestamos_Devolver
    @IdPrestamo          INT,
    @IdUsuarioDevolucion INT,
    @Observaciones       NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @IdLibro INT, @FechaDevolucion DATETIME2, @Existe BIT = 0;

        SELECT @IdLibro = IdLibro, @FechaDevolucion = FechaDevolucion, @Existe = 1
        FROM dbo.Prestamos WITH (UPDLOCK, ROWLOCK)
        WHERE IdPrestamo = @IdPrestamo;

        IF @Existe = 0
            THROW 50050, 'El préstamo no existe.', 1;
        IF @FechaDevolucion IS NOT NULL
            THROW 50051, 'Este préstamo ya fue devuelto.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuarioDevolucion AND Activo = 1)
            THROW 50041, 'El usuario que registra la devolución no existe o está inactivo.', 1;

        UPDATE dbo.Prestamos
        SET FechaDevolucion = SYSDATETIME(),
            IdUsuarioDevolucion = @IdUsuarioDevolucion,
            Observaciones = ISNULL(@Observaciones, Observaciones)
        WHERE IdPrestamo = @IdPrestamo;

        UPDATE dbo.Libros
        SET StockDisponible = StockDisponible + 1
        WHERE IdLibro = @IdLibro;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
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
